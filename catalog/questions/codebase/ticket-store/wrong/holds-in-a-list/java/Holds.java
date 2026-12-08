import java.util.ArrayList;
import java.util.HashSet;
import java.util.List;
import java.util.Set;

/** Seat holds: a buyer keeps seats for ten minutes while they decide, on the shop's own clock. */
class Holds {
    static final int HOLD_SECONDS = 600;
    static final int MOST_SEATS_HELD = 6;

    private static final class Hold {
        final String buyer;
        final String event;
        final Set<Integer> seats;
        final long ends;

        Hold(String buyer, String event, List<Integer> seats, long ends) {
            this.buyer = buyer;
            this.event = event;
            this.seats = new HashSet<>(seats);
            this.ends = ends;
        }
    }

    private long now;
    private List<Hold> holds = new ArrayList<>();

    String holder(String event, int seat) {
        for (Hold hold : holds) {
            if (hold.event.equals(event) && hold.seats.contains(seat)) return hold.buyer;
        }
        return null;
    }

    int heldIn(String event) {
        int n = 0;
        for (Hold hold : holds) if (hold.event.equals(event)) n += hold.seats.size();
        return n;
    }

    int heldBy(String buyer, String event) {
        int n = 0;
        for (Hold hold : holds) if (hold.buyer.equals(buyer) && hold.event.equals(event)) n += hold.seats.size();
        return n;
    }

    void hold(String buyer, String event, List<Integer> seats) {
        holds.add(new Hold(buyer, event, seats, now + HOLD_SECONDS));
    }

    void release(String event, int seat) {
        for (Hold hold : holds) if (hold.event.equals(event)) hold.seats.remove(seat);
        holds.removeIf(hold -> hold.seats.isEmpty());
    }

    void advance(int seconds) {
        now += seconds;
        holds.removeIf(hold -> hold.ends <= now);
    }
}
