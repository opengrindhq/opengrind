import java.util.HashMap;
import java.util.Map;

/** Knows the aircraft models and the flights, and runs every rule for who may be booked. */
class Schedule {
    private final Map<String, Aircraft> aircraft = new HashMap<>();
    private final Map<String, Flight> flights = new HashMap<>();
    private final Map<String, FareRule> fareRules = new HashMap<>();

    Schedule() {
        fareRules.put("flex", new Flex());
        fareRules.put("saver", new Saver());
    }

    boolean addAircraft(String model, int businessRows, int economyRows) {
        if (model.isEmpty() || aircraft.containsKey(model) || businessRows < 0 || economyRows < 0) {
            return false;
        }
        aircraft.put(model, new Aircraft(model, businessRows, economyRows));
        return true;
    }

    boolean addFlight(String flightId, String model) {
        Aircraft found = aircraft.get(model);
        if (flightId.isEmpty() || flights.containsKey(flightId) || found == null) {
            return false;
        }
        flights.put(flightId, new Flight(flightId, found));
        return true;
    }

    Booking book(String flightId, String passenger, String cabin, String fareType) {
        Flight flight = flights.get(flightId);
        if (flight == null || passenger.isEmpty() || !Aircraft.CABINS.contains(cabin)) {
            return null;
        }
        if (fareType == null) {
            return flight.book(passenger, cabin, "", 0);
        }
        int price = flight.price(cabin, fareType);
        return price == 0 ? null : flight.book(passenger, cabin, fareType, price);
    }

    Booking bookingOf(String flightId, String passenger) {
        Flight flight = flights.get(flightId);
        return flight == null ? null : flight.bookings.get(passenger);
    }

    int freeCount(String flightId, String cabin) {
        Flight flight = flights.get(flightId);
        return flight == null ? 0 : flight.freeCount(cabin);
    }

    boolean setFare(String flightId, String cabin, String fareType, int cents) {
        Flight flight = flights.get(flightId);
        if (flight == null || !Aircraft.CABINS.contains(cabin) || !fareRules.containsKey(fareType) || cents <= 0) {
            return false;
        }
        flight.setFare(cabin, fareType, cents);
        return true;
    }

    Booking cancel(String flightId, String passenger) {
        Flight flight = flights.get(flightId);
        return flight == null ? null : flight.cancel(passenger);
    }

    int refund(Booking booking) {
        FareRule rule = fareRules.get(booking.fareType);
        return rule == null ? 0 : rule.refund(booking.paid);
    }

    int swapAircraft(String flightId, String model) {
        Flight flight = flights.get(flightId);
        Aircraft next = aircraft.get(model);
        if (flight == null || next == null || !flight.reseat(next)) {
            return -1;
        }
        return flight.bookings.size();
    }
}
