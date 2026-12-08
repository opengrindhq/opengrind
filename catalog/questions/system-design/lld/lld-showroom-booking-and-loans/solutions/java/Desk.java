import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

/** Runs every move of a booking or a loan, so the two state machines stay linked in one place. */
class Desk {
    private final Stock stock = new Stock();
    private final Map<String, Booking> bookings = new LinkedHashMap<>();
    private final Map<String, Loan> loans = new LinkedHashMap<>();
    private int holdMinutes = 0;

    boolean addVehicle(String vin, String model, long price) {
        return stock.add(vin, model, price);
    }

    Booking book(String vin, String customer, long at) {
        Vehicle vehicle = stock.find(vin);
        if (vehicle == null || vehicle.held || customer.isEmpty()) return null;
        vehicle.held = true;
        Booking booking = new Booking("B-" + (bookings.size() + 1), vehicle, customer, at);
        bookings.put(booking.id, booking);
        return booking;
    }

    boolean cancel(String bookingId) {
        Booking booking = bookings.get(bookingId);
        return booking != null && release(booking, "cancelled");
    }

    boolean confirm(String bookingId) {
        Booking booking = bookings.get(bookingId);
        return booking != null && "held".equals(booking.state()) && booking.moveTo("confirmed");
    }

    Loan startLoan(String bookingId, String kindName, long amount, int months) {
        Booking booking = bookings.get(bookingId);
        LoanKind kind = kindNamed(kindName);
        if (booking == null || kind == null || !"held".equals(booking.state())) return null;
        if (!kind.accepts(amount, months, booking.vehicle.price)) return null;
        Loan loan = new Loan("L-" + (loans.size() + 1), booking, kind, amount, months);
        loans.put(loan.id, loan);
        booking.loan = loan;
        booking.moveTo("pending");
        return loan;
    }

    boolean verify(String loanId) {
        Loan loan = loans.get(loanId);
        return loan != null && loan.moveTo("verified");
    }

    boolean approve(String loanId) {
        Loan loan = loans.get(loanId);
        if (loan == null || !loan.canMoveTo("approved") || !loan.booking.canMoveTo("confirmed")) return false;
        loan.moveTo("approved");
        loan.booking.moveTo("confirmed");
        return true;
    }

    boolean reject(String loanId) {
        Loan loan = loans.get(loanId);
        if (loan == null || !loan.canMoveTo("rejected") || !loan.booking.canMoveTo("held")) return false;
        loan.moveTo("rejected");
        loan.booking.moveTo("held");
        return true;
    }

    void setHoldMinutes(int minutes) {
        if (minutes >= 1) holdMinutes = minutes;
    }

    int expire(long now) {
        if (holdMinutes < 1) return 0;
        int count = 0;
        for (Booking booking : bookings.values()) {
            if (now - booking.at >= holdMinutes && release(booking, "expired")) count++;
        }
        return count;
    }

    boolean isAvailable(String vin) {
        Vehicle vehicle = stock.find(vin);
        return vehicle != null && !vehicle.held;
    }

    List<String> available() {
        return stock.available();
    }

    Booking booking(String bookingId) {
        return bookings.get(bookingId);
    }

    Loan loan(String loanId) {
        return loans.get(loanId);
    }

    /** Ends a booking, frees its car and withdraws its loan if the loan is still in play. */
    private boolean release(Booking booking, String finalState) {
        if (!booking.moveTo(finalState)) return false;
        booking.vehicle.held = false;
        if (booking.loan != null) booking.loan.moveTo("withdrawn");
        return true;
    }

    private LoanKind kindNamed(String name) {
        return "standard".equals(name) ? new StandardLoan() : "short".equals(name) ? new ShortLoan() : null;
    }
}
