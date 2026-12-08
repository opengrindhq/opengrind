import java.util.ArrayList;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

/** One event: its capacity, ticket types and seats, and the registrations that hold a place. */
class Event {
    final String id;
    final String name;
    final int capacity;
    private final SeatMap seats;
    private final Map<String, TicketType> types = new LinkedHashMap<>();
    private final List<Registration> active = new ArrayList<>();

    Event(String id, String name, int capacity, SeatMap seats) {
        this.id = id;
        this.name = name;
        this.capacity = capacity;
        this.seats = seats;
    }

    int seatsLeft() {
        return capacity - active.size();
    }

    boolean isRegistered(String attendee) {
        for (Registration registration : active) {
            if (registration.attendee.equals(attendee)) {
                return true;
            }
        }
        return false;
    }

    boolean addType(String kind, int priceCents, int quota) {
        if (kind.isEmpty() || priceCents < 0 || quota < 1 || types.containsKey(kind)) {
            return false;
        }
        types.put(kind, new TicketType(kind, priceCents, quota));
        return true;
    }

    /** Checks everything first, then changes everything. Returns null when the request is refused. */
    Registration admit(String id, String attendee, String kind, String seat) {
        if (attendee.isEmpty() || seatsLeft() < 1 || isRegistered(attendee)) {
            return null;
        }
        TicketType ticketType = null;
        if (!kind.isEmpty()) {
            ticketType = types.get(kind);
            if (ticketType == null || ticketType.soldOut()) {
                return null;
            }
        }
        String place = "";
        if (seats != null) {
            place = seat.isEmpty() ? seats.firstFree() : seat;
            if (!seats.isFree(place)) {
                return null;
            }
        } else if (!seat.isEmpty()) {
            return null;
        }
        if (seats != null) {
            seats.take(place);
        }
        if (ticketType != null) {
            ticketType.sold++;
        }
        int price = ticketType == null ? 0 : ticketType.priceCents;
        Registration made = new Registration(id, attendee, this, kind, price, place);
        active.add(made);
        return made;
    }

    void release(Registration registration) {
        active.remove(registration);
        registration.active = false;
        if (!registration.kind.isEmpty()) {
            types.get(registration.kind).sold--;
        }
        if (seats != null && !registration.seat.isEmpty()) {
            seats.release(registration.seat);
        }
    }

    List<String> attendees() {
        List<String> names = new ArrayList<>();
        for (Registration registration : active) {
            names.add(registration.attendee);
        }
        return names;
    }

    List<String> freeSeats() {
        return seats == null ? new ArrayList<>() : seats.freeNames();
    }

    long revenue() {
        long total = 0;
        for (Registration registration : active) {
            total += registration.price;
        }
        return total;
    }
}
