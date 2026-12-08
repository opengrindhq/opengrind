import java.util.ArrayList;
import java.util.List;

/** The class the tests call. It only passes calls along and turns "nothing" into each method's answer. */
class EventPlatform {
    private final Registry registry = new Registry();

    public EventPlatform() {
    }

    public String createEvent(String name, int capacity) {
        return eventId(registry.createEvent(name, capacity));
    }

    public String signUp(String event, String attendee) {
        return registrationId(registry.signUp(event, attendee));
    }

    public boolean cancel(String registration) {
        return registry.cancel(registration);
    }

    public int seatsLeft(String event) {
        Event found = registry.event(event);
        return found == null ? 0 : found.seatsLeft();
    }

    public List<String> attendees(String event) {
        Event found = registry.event(event);
        return found == null ? new ArrayList<>() : found.attendees();
    }

    public boolean addTicketType(String event, String kind, int priceCents, int quota) {
        return registry.addTicketType(event, kind, priceCents, quota);
    }

    public String signUpAs(String event, String attendee, String kind) {
        return registrationId(registry.signUpAs(event, attendee, kind));
    }

    public int priceOf(String registration) {
        Registration found = registry.registration(registration);
        return found == null ? -1 : found.price;
    }

    public long revenue(String event) {
        Event found = registry.event(event);
        return found == null ? 0 : found.revenue();
    }

    public String createSeatedEvent(String name, int rows, int perRow) {
        return eventId(registry.createSeated(name, rows, perRow));
    }

    public String bookSeat(String event, String attendee, String seat) {
        return registrationId(registry.bookSeat(event, attendee, seat));
    }

    public String seatOf(String registration) {
        Registration found = registry.registration(registration);
        return found == null ? "" : found.seat;
    }

    public List<String> freeSeats(String event) {
        Event found = registry.event(event);
        return found == null ? new ArrayList<>() : found.freeSeats();
    }

    private static String eventId(Event found) {
        return found == null ? "" : found.id;
    }

    private static String registrationId(Registration found) {
        return found == null ? "" : found.id;
    }
}
