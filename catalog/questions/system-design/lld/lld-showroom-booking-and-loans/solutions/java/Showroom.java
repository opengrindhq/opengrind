import java.util.List;

/** The class the tests call. It only passes calls along and turns "nothing" into each method's answer. */
class Showroom {
    private final Desk desk = new Desk();

    public Showroom() {
    }

    public boolean addVehicle(String vin, String model, long priceCents) {
        return desk.addVehicle(vin, model, priceCents);
    }

    public String book(String vin, String customer, long at) {
        Booking booking = desk.book(vin, customer, at);
        return booking == null ? "" : booking.id;
    }

    public boolean cancel(String booking) {
        return desk.cancel(booking);
    }

    public String bookingState(String booking) {
        Booking found = desk.booking(booking);
        return found == null ? "" : found.state();
    }

    public boolean isAvailable(String vin) {
        return desk.isAvailable(vin);
    }

    public List<String> available() {
        return desk.available();
    }

    public String startLoan(String booking, String kind, long amount, int months) {
        Loan loan = desk.startLoan(booking, kind, amount, months);
        return loan == null ? "" : loan.id;
    }

    public boolean verify(String loan) {
        return desk.verify(loan);
    }

    public boolean approve(String loan) {
        return desk.approve(loan);
    }

    public boolean reject(String loan) {
        return desk.reject(loan);
    }

    public String loanState(String loan) {
        Loan found = desk.loan(loan);
        return found == null ? "" : found.state();
    }

    public boolean confirm(String booking) {
        return desk.confirm(booking);
    }

    public void setHoldMinutes(int minutes) {
        desk.setHoldMinutes(minutes);
    }

    public int expire(long now) {
        return desk.expire(now);
    }
}
