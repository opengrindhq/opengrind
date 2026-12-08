class RoutingRegistry {
    constructor() {
        this.regions = new Map();
    }

    addRegion(name, lat, lon, capacity) {
        if (this.regions.has(name)) return false;
        this.regions.set(name, { lat, lon, capacity, healthy: true });
        return true;
    }

    setHealth(name, healthy) {
        const r = this.regions.get(name);
        if (r === undefined) return false;
        r.healthy = healthy;
        return true;
    }

    nearest(lat, lon) {
        let bestName = null;
        let bestDist = 0;
        for (const [name, r] of this.regions) {
            if (!r.healthy || r.capacity <= 0) continue;
            const d = haversineKm(lat, lon, r.lat, r.lon);
            if (bestName === null || d < bestDist || (d === bestDist && name < bestName)) {
                bestName = name;
                bestDist = d;
            }
        }
        return bestName === null ? "none" : bestName;
    }
}

function haversineKm(lat1, lon1, lat2, lon2) {
    const toRad = (deg) => deg * Math.PI / 180;
    const p1 = toRad(lat1), p2 = toRad(lat2);
    const dp = p2 - p1;
    const dl = toRad(lon2 - lon1);
    const a = Math.sin(dp / 2) ** 2 + Math.cos(p1) * Math.cos(p2) * Math.sin(dl / 2) ** 2;
    return 2 * 6371.0 * Math.asin(Math.sqrt(a));
}
