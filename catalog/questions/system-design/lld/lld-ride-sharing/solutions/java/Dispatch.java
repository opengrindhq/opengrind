import java.util.HashMap;
import java.util.Map;

/** Matches riders to drivers and moves each trip through its states. */
class Dispatch {
    private final Fleet fleet;
    private final Tariff tariff;
    private final Matcher matcher = new NearestDriver();
    private final Map<String, Trip> trips = new HashMap<>();
    private final Map<String, Trip> openByRider = new HashMap<>();

    Dispatch(Fleet fleet, Tariff tariff) {
        this.fleet = fleet;
        this.tariff = tariff;
    }

    Trip request(String rider, int x, int y) {
        if (rider.isEmpty() || openByRider.containsKey(rider)) return null;
        Driver driver = matcher.pick(fleet.available(), x, y);
        if (driver == null) return null;
        Trip trip = new Trip("T-" + (trips.size() + 1), rider, driver);
        driver.trip = trip;
        trips.put(trip.id, trip);
        openByRider.put(rider, trip);
        return trip;
    }

    Trip find(String id) {
        return trips.get(id);
    }

    boolean arrive(String id, long at) {
        Trip trip = trips.get(id);
        return trip != null && trip.arrive(at);
    }

    boolean pickUp(String id, long at) {
        Trip trip = trips.get(id);
        return trip != null && trip.pickUp(at);
    }

    boolean dropOff(String id, long at) {
        Trip trip = trips.get(id);
        if (trip == null || !trip.dropOff(at)) return false;
        trip.fare = tariff.price(trip);
        close(trip);
        return true;
    }

    boolean cancel(String id) {
        Trip trip = trips.get(id);
        if (trip == null || !trip.cancel()) return false;
        close(trip);
        return true;
    }

    void close(Trip trip) {
        trip.driver.trip = null;
        openByRider.remove(trip.rider);
    }
}
