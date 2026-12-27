const EARTH_RADIUS_KM = 6371;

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
        let bestDistance = 0;
        for (const [name, r] of this.regions) {
            if (!r.healthy || r.capacity <= 0) continue;
            const distance = haversineKm(lat, lon, r.lat, r.lon);
            if (bestName === null || distance < bestDistance || (distance === bestDistance && name < bestName)) {
                bestName = name;
                bestDistance = distance;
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
    const northSouth = Math.sin(dp / 2) ** 2;
    const across = Math.sin(dl / 2) ** 2;
    // East-west gaps shrink toward the poles.
    const shrink = Math.cos(p1) * Math.cos(p2);
    const eastWest = shrink * across;
    // Rounding can push the sum just past 1 for opposite points.
    const a = Math.min(1, northSouth + eastWest);
    return 2 * EARTH_RADIUS_KM * Math.asin(Math.sqrt(a));
}
