import java.util.ArrayList;
import java.util.List;

/** The class the tests call. It only passes calls along and turns "nothing" into each method's answer. */
class Cinema {
    private final BoxOffice office;

    public Cinema(int holdMinutes) {
        office = new BoxOffice(holdMinutes);
    }

    public boolean addShow(String show, int rows, int perRow) {
        return office.addShow(show, rows, perRow);
    }

    public String hold(String show, List<String> seats, long at) {
        Hold made = office.hold(show, seats, at);
        return made == null ? "" : made.id;
    }

    public boolean release(String hold, long at) {
        return office.release(hold, at);
    }

    public String seatState(String show, String seat, long at) {
        Seat found = office.seat(show, seat);
        return found == null ? "" : found.state(at);
    }

    public int freeSeats(String show, long at) {
        return office.freeCount(show, at);
    }

    public String pay(String hold, long at) {
        Booking booking = office.pay(hold, at);
        return booking == null ? "" : booking.id;
    }

    public boolean cancel(String booking) {
        return office.cancel(booking);
    }

    public List<String> seatsOf(String booking) {
        Booking found = office.activeBooking(booking);
        return found == null ? new ArrayList<>() : found.seatNames();
    }

    public boolean setRowKind(String show, String row, String kind) {
        return office.setRowKind(show, row, kind);
    }

    public boolean setPrice(String show, String kind, int cents) {
        return office.setPrice(show, kind, cents);
    }

    public long quote(String hold, long at) {
        Hold found = office.activeHold(hold, at);
        return found == null ? -1 : found.price();
    }

    public long total(String booking) {
        Booking found = office.activeBooking(booking);
        return found == null ? -1 : found.cents;
    }

    public boolean changeSeats(String booking, List<String> seats, long at) {
        return office.changeSeats(booking, seats, at);
    }
}
