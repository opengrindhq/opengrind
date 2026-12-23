class UndergroundSystem {
    private record TapIn(String station, int time) {}

    private record Trip(String start, String end, int duration) {}

    private final Map<Integer, TapIn> tappedIn = new HashMap<>();  // rider id -> station and time of tap-in
    private final List<Trip> trips = new ArrayList<>();  // every finished trip

    public UndergroundSystem() {
    }

    public void checkIn(int id, String stationName, int t) {
        tappedIn.put(id, new TapIn(stationName, t));
    }

    public void checkOut(int id, String stationName, int t) {
        TapIn tapIn = tappedIn.remove(id);
        int duration = t - tapIn.time();
        trips.add(new Trip(tapIn.station(), stationName, duration));
    }

    public double getAverageTime(String startStation, String endStation) {
        // Read every finished trip, and add up the times of those that went this way.
        long total = 0;  // the sum can pass the int range
        int count = 0;
        for (Trip trip : trips) {
            if (trip.start().equals(startStation) && trip.end().equals(endStation)) {
                total += trip.duration();
                count++;
            }
        }
        return (double) total / count;
    }
}
