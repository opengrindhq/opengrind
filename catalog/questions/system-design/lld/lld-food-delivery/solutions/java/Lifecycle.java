import java.util.Map;

/** The only moves an order may make: from a status, by an action, to the next status. */
class Lifecycle {
    static final String PLACED = "placed";
    static final String ACCEPTED = "accepted";
    static final String PREPARED = "prepared";
    static final String PICKED_UP = "picked_up";
    static final String DELIVERED = "delivered";

    private static final Map<String, String> MOVES = Map.of(
            PLACED + " accept", ACCEPTED,
            ACCEPTED + " ready", PREPARED,
            PREPARED + " pick_up", PICKED_UP,
            PICKED_UP + " deliver", DELIVERED);

    static String next(String status, String action) {
        return MOVES.get(status + " " + action);
    }
}
