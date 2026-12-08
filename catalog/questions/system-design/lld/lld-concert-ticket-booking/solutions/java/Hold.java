import java.util.ArrayList;
import java.util.List;

/** Seats kept for one fan until a time. */
class Hold {
    final String fan;
    final Section section;
    final List<Seat> seats;
    final long expiresAt;

    Hold(String fan, Section section, List<Seat> seats, long expiresAt) {
        this.fan = fan;
        this.section = section;
        this.seats = seats;
        this.expiresAt = expiresAt;
    }

    List<String> names() {
        List<String> names = new ArrayList<>();
        for (Seat seat : seats) {
            names.add(seat.name);
        }
        return names;
    }
}
