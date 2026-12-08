/** One reservation: a car held for the days start up to end, and where it is in its life. */
class Reservation {
    static final String BOOKED = "booked";
    static final String PICKED = "picked";
    static final String RETURNED = "returned";
    static final String CANCELLED = "cancelled";

    final String id;
    final String customer;
    final Car car;
    final String branch;
    final int start;
    final int end;
    String state = BOOKED;

    Reservation(String id, String customer, Car car, String branch, int start, int end) {
        this.id = id;
        this.customer = customer;
        this.car = car;
        this.branch = branch;
        this.start = start;
        this.end = end;
    }

    boolean active() {
        return BOOKED.equals(state) || PICKED.equals(state);
    }

    boolean overlaps(int otherStart, int otherEnd) {
        return start < otherEnd && otherStart < end;
    }
}
