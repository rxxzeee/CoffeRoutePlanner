(function initializeRoutePlanner() {
    const mapContainer = document.getElementById("deliveryMap");
    if (!mapContainer) {
        return;
    }

    const mapNodesElement = document.getElementById("mapNodesData");
    const mapNodes = JSON.parse(mapNodesElement.textContent ?? "[]");
    const coffeeShopSelect = document.getElementById("coffeeShopId");
    const buildRouteBtn = document.getElementById("buildRouteBtn");
    const deliveryPointText = document.getElementById("deliveryPointText");
    const routeError = document.getElementById("routeError");
    const totalTime = document.getElementById("totalTime");
    const totalDistance = document.getElementById("totalDistance");
    const routeNodesFlow = document.getElementById("routeNodesFlow");
    const segmentsBody = document.getElementById("segmentsBody");

    const map = L.map("deliveryMap").setView([50.4501, 30.5234], 12);
    L.tileLayer("https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png", {
        attribution: "&copy; OpenStreetMap contributors"
    }).addTo(map);

    const routeLayer = L.layerGroup().addTo(map);
    let deliveryMarker = null;
    let selectedDeliveryPoint = null;

    mapNodes.forEach((node) => {
        const icon = L.divIcon({
            className: node.isCoffeeShop ? "map-marker-coffee" : "map-marker-point",
            html: node.isCoffeeShop ? "C" : "N",
            iconSize: [24, 24]
        });

        L.marker([node.latitude, node.longitude], { icon })
            .addTo(map)
            .bindPopup(`<strong>${node.name}</strong>`);
    });

    map.on("click", (event) => {
        const { lat, lng } = event.latlng;
        selectedDeliveryPoint = { latitude: lat, longitude: lng };

        if (deliveryMarker) {
            deliveryMarker.setLatLng([lat, lng]);
        } else {
            deliveryMarker = L.marker([lat, lng]).addTo(map).bindPopup("Точка доставки");
        }

        deliveryPointText.textContent = `${lat.toFixed(5)}, ${lng.toFixed(5)}`;
        hideError();
    });

    buildRouteBtn.addEventListener("click", async () => {
        hideError();
        routeLayer.clearLayers();

        const startNodeId = coffeeShopSelect.value;
        if (!startNodeId) {
            showError("Спочатку оберіть кав'ярню.");
            return;
        }

        if (!selectedDeliveryPoint) {
            showError("Оберіть точку доставки кліком по карті.");
            return;
        }

        buildRouteBtn.disabled = true;
        buildRouteBtn.textContent = "Побудова...";

        try {
            const response = await fetch("/api/routes/shortest", {
                method: "POST",
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify({
                    startNodeId,
                    deliveryLatitude: selectedDeliveryPoint.latitude,
                    deliveryLongitude: selectedDeliveryPoint.longitude
                })
            });

            const data = await response.json();
            if (!response.ok) {
                showError(data.message ?? "Не вдалося побудувати маршрут.");
                return;
            }

            renderResult(data);
        } catch {
            showError("Помилка з'єднання із сервером.");
        } finally {
            buildRouteBtn.disabled = false;
            buildRouteBtn.textContent = "Побудувати маршрут";
        }
    });

    function renderResult(data) {
        totalTime.textContent = `${data.totalTimeMinutes} хв`;
        totalDistance.textContent = `${data.totalDistanceKm} км`;
        routeNodesFlow.innerHTML = data.nodeSequence.map((name) => `<span class="route-node">${name}</span>`).join('<span class="route-arrow">→</span>');

        const rows = data.segments.map((segment) => `
            <tr>
                <td>${segment.from}</td>
                <td>${segment.to}</td>
                <td>${segment.street}</td>
                <td>${Number(segment.distanceKm).toFixed(2)}</td>
                <td>${Number(segment.travelMinutes).toFixed(1)}</td>
            </tr>`);

        segmentsBody.innerHTML = rows.length > 0 ? rows.join("") : '<tr><td colspan="5" class="text-secondary">Дані відсутні.</td></tr>';

        const latLngs = data.polyline.map((point) => [point[0], point[1]]);
        const routeLine = L.polyline(latLngs, {
            color: "#6f4e37",
            weight: 6,
            opacity: 0.85
        });

        routeLayer.addLayer(routeLine);
        routeLayer.addLayer(L.circleMarker(latLngs[latLngs.length - 1], {
            radius: 7,
            color: "#c0392b",
            fillColor: "#e74c3c",
            fillOpacity: 0.9
        }).bindPopup("Точка доставки"));

        map.fitBounds(routeLine.getBounds(), { padding: [30, 30] });
    }

    function showError(message) {
        routeError.textContent = message;
        routeError.classList.remove("d-none");
    }

    function hideError() {
        routeError.classList.add("d-none");
    }
})();
