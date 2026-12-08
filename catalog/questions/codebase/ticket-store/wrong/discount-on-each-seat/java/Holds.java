import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.PriorityQueue;

/** Seat holds: a buyer keeps seats for ten minutes while they decide, on the shop's own clock. */
class Holds {
    static final int HOLD_SECONDS = 600;
    static final int MOST_SEATS_HELD = 6; // by one buyer, in one event

    private record Holder(String buyer, int hold) {}

    private record Ending(long ends, int hold, String event, int seat) {}

    private long now; // seconds on the shop's clock
    private final Map<String, Map<Integer, Holder>> holder = new HashMap<>(); // event id -> seat -> who holds it
    private final Map<String, Integer> byBuyer = new HashMap<>();             // buyer and event id -> seats held
    private final Map<String, Integer> inEvent = new HashMap<>();             // event id -> seats held
    private final PriorityQueue<Ending> ending = new PriorityQueue<>((a, b) ->
            a.ends() != b.ends() ? Long.compare(a.ends(), b.ends()) : Integer.compare(a.hold(), b.hold()));
    private int made;

    /** Who holds the seat now, or null. */
    String holder(String event, int seat) {
        Map<Integer, Holder> seats = holder.get(event);
        Holder held = seats == null ? null : seats.get(seat);
        return held == null ? null : held.buyer();
    }

    int heldIn(String event) {
        return inEvent.getOrDefault(event, 0);
    }

    int heldBy(String buyer, String event) {
        return byBuyer.getOrDefault(buyer + "\n" + event, 0);
    }

    /** Holds the seats for the buyer from now. The caller has checked that none is sold or held. */
    void hold(String buyer, String event, List<Integer> seats) {
        made++;
        Map<Integer, Holder> held = holder.computeIfAbsent(event, e -> new HashMap<>());
        for (int seat : seats) {
            held.put(seat, new Holder(buyer, made));
            ending.add(new Ending(now + HOLD_SECONDS, made, event, seat));
        }
        count(buyer, event, seats.size());
    }

    /** Ends the hold on one seat, if it has one: it was bought, or its time is up. */
    void release(String event, int seat) {
        Map<Integer, Holder> seats = holder.get(event);
        Holder held = seats == null ? null : seats.remove(seat);
        if (held != null) count(held.buyer(), event, -1);
    }

    /** Moves the clock on. A hold ends the moment its ten minutes are up. */
    void advance(int seconds) {
        now += seconds;
        while (!ending.isEmpty() && ending.peek().ends() <= now) {
            Ending next = ending.poll();
            Map<Integer, Holder> seats = holder.get(next.event());
            Holder held = seats == null ? null : seats.get(next.seat());
            if (held != null && held.hold() == next.hold()) release(next.event(), next.seat());
        }
    }

    private void count(String buyer, String event, int change) {
        byBuyer.merge(buyer + "\n" + event, change, Integer::sum);
        inEvent.merge(event, change, Integer::sum);
    }
}
