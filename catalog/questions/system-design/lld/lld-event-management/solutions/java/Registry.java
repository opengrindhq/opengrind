import java.util.LinkedHashMap;
import java.util.Map;

/** Owns the events and every registration, and makes the ids. */
class Registry {
    private final Map<String, Event> events = new LinkedHashMap<>();
    private final Map<String, Registration> registrations = new LinkedHashMap<>();

    Event event(String eventId) {
        return events.get(eventId);
    }

    Registration registration(String registrationId) {
        Registration found = registrations.get(registrationId);
        return found != null && found.active ? found : null;
    }

    Event createEvent(String name, int capacity) {
        if (name.isEmpty() || capacity < 1) {
            return null;
        }
        return add(new Event(nextEventId(), name, capacity, null));
    }

    Event createSeated(String name, int rows, int perRow) {
        if (name.isEmpty() || rows < 1 || rows > 26 || perRow < 1 || perRow > 100) {
            return null;
        }
        return add(new Event(nextEventId(), name, rows * perRow, new SeatMap(rows, perRow)));
    }

    boolean addTicketType(String eventId, String kind, int priceCents, int quota) {
        Event found = events.get(eventId);
        return found != null && found.addType(kind, priceCents, quota);
    }

    Registration signUp(String eventId, String attendee) {
        return admit(eventId, attendee, "", "");
    }

    Registration signUpAs(String eventId, String attendee, String kind) {
        if (kind.isEmpty()) {
            return null;
        }
        return admit(eventId, attendee, kind, "");
    }

    Registration bookSeat(String eventId, String attendee, String seat) {
        if (seat.isEmpty()) {
            return null;
        }
        return admit(eventId, attendee, "", seat);
    }

    Registration admit(String eventId, String attendee, String kind, String seat) {
        Event found = events.get(eventId);
        if (found == null) {
            return null;
        }
        Registration made = found.admit("R-" + (registrations.size() + 1), attendee, kind, seat);
        if (made != null) {
            registrations.put(made.id, made);
        }
        return made;
    }

    boolean cancel(String registrationId) {
        Registration found = registration(registrationId);
        if (found == null) {
            return false;
        }
        found.event.release(found);
        return true;
    }

    private String nextEventId() {
        return "E-" + (events.size() + 1);
    }

    private Event add(Event event) {
        events.put(event.id, event);
        return event;
    }
}
