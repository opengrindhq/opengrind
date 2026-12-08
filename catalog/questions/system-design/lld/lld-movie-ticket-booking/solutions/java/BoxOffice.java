import java.util.HashMap;
import java.util.List;
import java.util.Map;

/** Every show, hold and booking, and the one place where seats change hands. */
class BoxOffice {
    private final long holdMinutes;
    private final Map<String, Show> shows = new HashMap<>();
    private final Map<String, Hold> holds = new HashMap<>();
    private final Map<String, Booking> bookings = new HashMap<>();

    BoxOffice(long holdMinutes) {
        this.holdMinutes = holdMinutes;
    }

    boolean addShow(String name, int rows, int perRow) {
        if (name.isEmpty() || shows.containsKey(name) || rows < 1 || rows > 26 || perRow < 1 || perRow > 50) {
            return false;
        }
        shows.put(name, new Show(name, rows, perRow));
        return true;
    }

    Seat seat(String showName, String seatName) {
        Show show = shows.get(showName);
        return show == null ? null : show.seat(seatName);
    }

    int freeCount(String showName, long now) {
        Show show = shows.get(showName);
        return show == null ? 0 : show.freeCount(now);
    }

    Hold hold(String showName, List<String> names, long now) {
        Show show = shows.get(showName);
        List<Seat> seats = show == null ? null : show.pick(names);
        if (seats == null) {
            return null;
        }
        for (Seat seat : seats) {
            if (!seat.isFree(now)) {
                return null;
            }
        }
        Hold made = new Hold("H-" + (holds.size() + 1), show, seats, now + holdMinutes);
        for (Seat seat : seats) {
            seat.hold = made;
        }
        holds.put(made.id, made);
        return made;
    }

    Hold activeHold(String id, long now) {
        Hold hold = holds.get(id);
        return hold != null && hold.activeAt(now) ? hold : null;
    }

    boolean release(String id, long now) {
        Hold hold = activeHold(id, now);
        if (hold == null) {
            return false;
        }
        hold.done = true;
        return true;
    }

    Booking pay(String holdId, long now) {
        Hold hold = activeHold(holdId, now);
        if (hold == null) {
            return null;
        }
        hold.done = true;
        Booking booking = new Booking("B-" + (bookings.size() + 1), hold.show, hold.seats, hold.price());
        for (Seat seat : booking.seats) {
            seat.booking = booking;
        }
        bookings.put(booking.id, booking);
        return booking;
    }

    Booking activeBooking(String id) {
        Booking booking = bookings.get(id);
        return booking != null && !booking.cancelled ? booking : null;
    }

    boolean cancel(String id) {
        Booking booking = activeBooking(id);
        if (booking == null) {
            return false;
        }
        booking.cancelled = true;
        for (Seat seat : booking.seats) {
            seat.booking = null;
        }
        return true;
    }

    boolean setRowKind(String showName, String row, String kind) {
        Show show = shows.get(showName);
        return show != null && show.setRowKind(row, kind);
    }

    boolean setPrice(String showName, String kind, int cents) {
        Show show = shows.get(showName);
        return show != null && show.prices.setPrice(kind, cents);
    }

    boolean changeSeats(String id, List<String> names, long now) {
        Booking booking = activeBooking(id);
        List<Seat> seats = booking == null ? null : booking.show.pick(names);
        if (seats == null) {
            return false;
        }
        for (Seat seat : seats) {
            if (seat.booking != booking && !seat.isFree(now)) {
                return false;
            }
        }
        for (Seat seat : booking.seats) {
            seat.booking = null;
        }
        for (Seat seat : seats) {
            seat.booking = booking;
        }
        booking.seats = seats;
        booking.cents = booking.show.prices.priceOf(seats);
        return true;
    }
}
