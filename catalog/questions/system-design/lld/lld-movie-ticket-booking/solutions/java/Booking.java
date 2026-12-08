import java.util.ArrayList;
import java.util.List;

/** A paid set of seats, with the cents it was charged. */
class Booking {
    final String id;
    final Show show;
    List<Seat> seats;
    long cents;
    boolean cancelled = false;

    Booking(String id, Show show, List<Seat> seats, long cents) {
        this.id = id;
        this.show = show;
        this.seats = new ArrayList<>(seats);
        this.cents = cents;
    }

    List<String> seatNames() {
        List<String> names = new ArrayList<>();
        for (Seat seat : seats) {
            names.add(seat.name);
        }
        return names;
    }
}
