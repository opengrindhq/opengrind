import java.util.ArrayList;
import java.util.List;

/** One stay in one room, and the nights it still holds. */
class Booking {
    static final String BOOKED = "booked";
    static final String IN = "in";
    static final String OUT = "out";
    static final String CANCELLED = "cancelled";

    final String id;
    final String guest;
    final Room room;
    final int start;
    int end;
    String state = BOOKED;
    int checkedIn = 0;
    int checkedOut = 0;
    final List<Charge> charges = new ArrayList<>();
    Bill bill = null;

    Booking(String id, String guest, Room room, int start, int end) {
        this.id = id;
        this.guest = guest;
        this.room = room;
        this.start = start;
        this.end = end;
    }

    /** Whether this booking still holds any night from start up to, not including, end. */
    boolean blocks(int from, int until) {
        if (CANCELLED.equals(state)) {
            return false;
        }
        int last = OUT.equals(state) ? checkedOut : end;
        return start < until && from < last;
    }
}
