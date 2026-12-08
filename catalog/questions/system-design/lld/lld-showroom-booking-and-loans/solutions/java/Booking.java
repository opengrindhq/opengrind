import java.util.List;
import java.util.Map;

/** One car held for one customer, with its own state machine. */
class Booking {
    static final Map<String, List<String>> MOVES = Map.of(
        "held", List.of("pending", "confirmed", "cancelled", "expired"),
        "pending", List.of("held", "confirmed", "cancelled", "expired"),
        "confirmed", List.of("cancelled"),
        "cancelled", List.<String>of(),
        "expired", List.<String>of());

    final String id;
    final Vehicle vehicle;
    final String customer;
    final long at;
    Loan loan = null;
    private final Lifecycle lifecycle = new Lifecycle("held", MOVES);

    Booking(String id, Vehicle vehicle, String customer, long at) {
        this.id = id;
        this.vehicle = vehicle;
        this.customer = customer;
        this.at = at;
    }

    String state() {
        return lifecycle.state;
    }

    boolean canMoveTo(String next) {
        return lifecycle.canMoveTo(next);
    }

    boolean moveTo(String next) {
        return lifecycle.moveTo(next);
    }
}
