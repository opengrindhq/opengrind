import java.util.ArrayList;
import java.util.Comparator;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/** One seat of an event. */
class Seat {
    final int number;
    int order; // the order that bought it, or 0 while it is for sale

    Seat(int number) {
        this.number = number;
    }

    boolean isFree() {
        return order == 0;
    }
}

class Event {
    final String id;
    final String when;    // for the pages
    final long starts;    // in minutes, see Dates
    final int capacity;
    final int price;      // in cents, for each seat
    final Map<Integer, Seat> seats = new HashMap<>();

    Event(String id, String when, long starts, int capacity, int price) {
        this.id = id;
        this.when = when;
        this.starts = starts;
        this.capacity = capacity;
        this.price = price;
        for (int number = 1; number <= capacity; number++) seats.put(number, new Seat(number));
    }

    boolean hasSeat(int number) {
        return seats.containsKey(number);
    }

    boolean isFree(int number) {
        return seats.get(number).isFree();
    }

    void sell(int number, int orderNumber) {
        seats.get(number).order = orderNumber;
    }

    void release(int number) {
        seats.get(number).order = 0;
    }

    int seatsLeft() {
        int left = 0;
        for (Seat seat : seats.values()) {
            if (seat.isFree()) left++;
        }
        return left;
    }
}

/** Every event, and the search the shop's pages make. */
class EventCatalog {
    private final List<Event> events = new ArrayList<>(); // in the order they were added
    private final Map<String, Event> byId = new HashMap<>();

    /** Adds an event. An id already in the catalogue is left as it was. */
    boolean add(Event event) {
        if (byId.containsKey(event.id)) return false;
        events.add(event);
        byId.put(event.id, event);
        return true;
    }

    Event get(String id) {
        return byId.get(id);
    }

    /** The events from firstDay to lastDay, both days included, earliest first. */
    List<Event> between(String firstDay, String lastDay) throws DateException {
        long start = Dates.parseDay(firstDay);
        long end = Dates.parseDay(lastDay);
        List<Event> found = new ArrayList<>();
        for (Event event : events) {
            if (start <= event.starts && event.starts <= end) found.add(event);
        }
        return earliestFirst(found);
    }

    /** Events in the order they happen. Events at the same time keep the order they came in. */
    static List<Event> earliestFirst(List<Event> found) {
        found.sort(Comparator.comparing(event -> event.when));
        return found;
    }
}
