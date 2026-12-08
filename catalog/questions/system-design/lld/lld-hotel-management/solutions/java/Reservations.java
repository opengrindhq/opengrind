import java.util.LinkedHashMap;
import java.util.Map;

/** Keeps every booking by id and answers whether a room is free on some nights. */
class Reservations {
    private final Map<String, Booking> byId = new LinkedHashMap<>();

    Booking create(String guest, Room room, int start, int end) {
        String id = "B-" + (byId.size() + 1);
        Booking booking = new Booking(id, guest, room, start, end);
        byId.put(id, booking);
        return booking;
    }

    Booking get(String id) {
        return byId.get(id);
    }

    boolean isFree(Room room, int start, int end) {
        for (Booking booking : byId.values()) {
            if (booking.room == room && booking.blocks(start, end)) {
                return false;
            }
        }
        return true;
    }
}
