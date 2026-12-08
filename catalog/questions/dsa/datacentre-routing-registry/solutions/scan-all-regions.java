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

    private final Map<String, Region> regions = new HashMap<>();

    private static double haversineKm(double lat1, double lon1, double lat2, double lon2) {
        double p1 = Math.toRadians(lat1), p2 = Math.toRadians(lat2);
        double dp = p2 - p1;
        double dl = Math.toRadians(lon2 - lon1);
        double a = Math.sin(dp / 2) * Math.sin(dp / 2) + Math.cos(p1) * Math.cos(p2) * Math.sin(dl / 2) * Math.sin(dl / 2);
        return 2 * 6371.0 * Math.asin(Math.sqrt(a));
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
        double bestDist = 0;
        for (Map.Entry<String, Region> e : regions.entrySet()) {
            Region r = e.getValue();
            if (!r.healthy || r.capacity <= 0) continue;
            String name = e.getKey();
            double d = haversineKm(lat, lon, r.lat, r.lon);
            if (bestName == null || d < bestDist || (d == bestDist && name.compareTo(bestName) < 0)) {
                bestName = name;
                bestDist = d;
            }
        }
        return bestName == null ? "none" : bestName;
    }
}
