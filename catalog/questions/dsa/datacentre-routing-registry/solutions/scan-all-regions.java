class RoutingRegistry {
    private static class Region {
        double lat, lon;
        int capacity;
        boolean healthy;

        Region(double lat, double lon, int capacity) {
            this.lat = lat;
            this.lon = lon;
            this.capacity = capacity;
            this.healthy = true;
        }
    }

    private static final double EARTH_RADIUS_KM = 6371.0;
    private final Map<String, Region> regions = new HashMap<>();

    private static double haversineKm(double lat1, double lon1, double lat2, double lon2) {
        double p1 = Math.toRadians(lat1), p2 = Math.toRadians(lat2);
        double dp = p2 - p1;
        double dl = Math.toRadians(lon2 - lon1);
        double northSouth = Math.sin(dp / 2) * Math.sin(dp / 2);
        double across = Math.sin(dl / 2) * Math.sin(dl / 2);
        // East-west gaps shrink toward the poles.
        double shrink = Math.cos(p1) * Math.cos(p2);
        double eastWest = shrink * across;
        // Rounding can push the sum just past 1 for opposite points.
        double a = Math.min(1.0, northSouth + eastWest);
        return 2 * EARTH_RADIUS_KM * Math.asin(Math.sqrt(a));
    }

    public boolean addRegion(String name, double lat, double lon, int capacity) {
        if (regions.containsKey(name)) return false;
        regions.put(name, new Region(lat, lon, capacity));
        return true;
    }

    public boolean setHealth(String name, boolean healthy) {
        Region r = regions.get(name);
        if (r == null) return false;
        r.healthy = healthy;
        return true;
    }

    public String nearest(double lat, double lon) {
        String bestName = null;
        double bestDistance = 0;
        for (Map.Entry<String, Region> e : regions.entrySet()) {
            Region r = e.getValue();
            if (!r.healthy || r.capacity <= 0) continue;
            String name = e.getKey();
            double distance = haversineKm(lat, lon, r.lat, r.lon);
            if (bestName == null || distance < bestDistance || (distance == bestDistance && name.compareTo(bestName) < 0)) {
                bestName = name;
                bestDistance = distance;
            }
        }
        return bestName == null ? "none" : bestName;
    }
}
