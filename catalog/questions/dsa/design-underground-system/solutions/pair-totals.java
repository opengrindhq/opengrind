class UndergroundSystem {
    // rider id -> the station and the time of the tap-in
    private final Map<Integer, String> stationOf = new HashMap<>();
    private final Map<Integer, Integer> timeOf = new HashMap<>();
    // "start,end" -> {sum of trip durations, number of trips}; long, since the sums can pass the int range
    private final Map<String, long[]> totals = new HashMap<>();

    public void checkIn(int id, String stationName, int t) {
        stationOf.put(id, stationName);
        timeOf.put(id, t);
    }

    public void checkOut(int id, String stationName, int t) {
        String start = stationOf.remove(id);
        int tIn = timeOf.remove(id);
        long[] entry = totals.computeIfAbsent(start + "," + stationName, k -> new long[2]);
        entry[0] += t - tIn;
        entry[1]++;
    }

    public double getAverageTime(String startStation, String endStation) {
        long[] entry = totals.get(startStation + "," + endStation);
        return (double) entry[0] / entry[1];
    }
}
