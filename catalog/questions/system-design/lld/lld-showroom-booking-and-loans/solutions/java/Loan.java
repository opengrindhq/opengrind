import java.util.List;
import java.util.Map;

/** One loan application for a booking, with its own state machine. */
class Loan {
    static final Map<String, List<String>> MOVES = Map.of(
        "applied", List.of("verified", "rejected", "withdrawn"),
        "verified", List.of("approved", "rejected", "withdrawn"),
        "approved", List.of("withdrawn"),
        "rejected", List.<String>of(),
        "withdrawn", List.<String>of());

    final String id;
    final Booking booking;
    final LoanKind kind;
    final long amount;
    final int months;
    private final Lifecycle lifecycle = new Lifecycle("applied", MOVES);

    Loan(String id, Booking booking, LoanKind kind, long amount, int months) {
        this.id = id;
        this.booking = booking;
        this.kind = kind;
        this.amount = amount;
        this.months = months;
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
