/** The class the tests call. It only passes calls along and turns "nothing" into each method's answer. */
class RideShare {
    private final Fleet fleet = new Fleet();
    private final Tariff tariff = new Tariff();
    private final Dispatch dispatch = new Dispatch(fleet, tariff);

    public RideShare() {
    }

    public boolean addDriver(String driver, int x, int y) {
        return fleet.add(driver, x, y);
    }

    public boolean goOffline(String driver) {
        return fleet.goOffline(driver);
    }

    public boolean move(String driver, int x, int y) {
        return fleet.move(driver, x, y);
    }

    public String request(String rider, int x, int y) {
        Trip trip = dispatch.request(rider, x, y);
        return trip == null ? "" : trip.id;
    }

    public String driverOf(String trip) {
        Trip found = dispatch.find(trip);
        return found == null ? "" : found.driver.name;
    }

    public boolean pickUp(String trip, long at) {
        return dispatch.pickUp(trip, at);
    }

    public boolean dropOff(String trip, long at) {
        return dispatch.dropOff(trip, at);
    }

    public boolean cancel(String trip) {
        return dispatch.cancel(trip);
    }

    public String tripState(String trip) {
        Trip found = dispatch.find(trip);
        return found == null ? "" : found.state;
    }

    public void setRates(int baseCents, int centsPerUnit, int centsPerMinute) {
        tariff.setRates(baseCents, centsPerUnit, centsPerMinute);
    }

    public long distance(String trip) {
        Trip found = dispatch.find(trip);
        return found == null ? -1 : found.distance;
    }

    public long fare(String trip) {
        Trip found = dispatch.find(trip);
        return found == null ? -1 : found.fare;
    }

    public boolean arrive(String trip, long at) {
        return dispatch.arrive(trip, at);
    }

    public void setWaiting(int freeMinutes, int centsPerMinute) {
        tariff.setWaiting(freeMinutes, centsPerMinute);
    }
}
