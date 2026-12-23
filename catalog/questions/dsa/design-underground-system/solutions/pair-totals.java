class UndergroundSystem {
    private record TapIn(String station, int time) {}

    private final Map<Integer, TapIn> tappedIn = new HashMap<>();  // rider id -> station and time of tap-in
    // "start,end" -> {sum of trip durations, number of trips}; long, since the sums can pass the int range
    private final Map<String, long[]> totals = new HashMap<>();

    public UndergroundSystem() {
    }

    public void checkIn(int id, String stationName, int t) {
        tappedIn.put(id, new TapIn(stationName, t));
    }

    public void checkOut(int id, String stationName, int t) {
        TapIn tapIn = tappedIn.remove(id);
        int duration = t - tapIn.time();
        String pair = tapIn.station() + "," + stationName;  // no name holds a comma, so two pairs never share a key
        long[] entry = totals.computeIfAbsent(pair, k -> new long[2]);
        entry[0] += duration;
        entry[1]++;
    }

    public double getAverageTime(String startStation, String endStation) {
        String pair = startStation + "," + endStation;
        long[] entry = totals.get(pair);
        long total = entry[0], count = entry[1];
        return (double) total / count;
    }
}
