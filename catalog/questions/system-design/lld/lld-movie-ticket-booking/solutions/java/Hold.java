import java.util.List;

/** A claim on some seats that ends at a set time unless it is paid for first. */
class Hold {
    final String id;
    final Show show;
    final List<Seat> seats;
    final long until;
    boolean done = false;

    Hold(String id, Show show, List<Seat> seats, long until) {
        this.id = id;
        this.show = show;
        this.seats = seats;
        this.until = until;
    }

    boolean activeAt(long now) {
        return !done && now < until;
    }

    long price() {
        return show.prices.priceOf(seats);
    }
}
