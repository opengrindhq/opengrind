import java.util.HashMap;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

/** One flight: its own seats, its prices and its bookings in the order they were made. */
class Flight {
    final String id;
    Aircraft aircraft;
    List<Seat> seats;
    final Map<String, Booking> bookings = new LinkedHashMap<>();
    private final Map<String, Integer> fares = new HashMap<>();

    Flight(String id, Aircraft aircraft) {
        this.id = id;
        this.aircraft = aircraft;
        this.seats = aircraft.makeSeats();
    }

    Seat firstFree(String cabin) {
        for (Seat seat : seats) {
            if (seat.cabin.equals(cabin) && !seat.taken) {
                return seat;
            }
        }
        return null;
    }

    int freeCount(String cabin) {
        int free = 0;
        for (Seat seat : seats) {
            if (seat.cabin.equals(cabin) && !seat.taken) {
                free++;
            }
        }
        return free;
    }

    void setFare(String cabin, String fareType, int cents) {
        fares.put(cabin + "/" + fareType, cents);
    }

    int price(String cabin, String fareType) {
        return fares.getOrDefault(cabin + "/" + fareType, 0);
    }

    Booking book(String passenger, String cabin, String fareType, int paid) {
        if (bookings.containsKey(passenger)) {
            return null;
        }
        Seat seat = firstFree(cabin);
        if (seat == null) {
            return null;
        }
        seat.taken = true;
        Booking booking = new Booking(passenger, seat, fareType, paid);
        bookings.put(passenger, booking);
        return booking;
    }

    Booking cancel(String passenger) {
        Booking booking = bookings.remove(passenger);
        if (booking != null) {
            booking.seat.taken = false;
        }
        return booking;
    }

    boolean reseat(Aircraft next) {
        List<Seat> nextSeats = next.makeSeats();
        for (String cabin : Aircraft.CABINS) {
            int need = 0;
            int room = 0;
            for (Booking booking : bookings.values()) {
                if (booking.seat.cabin.equals(cabin)) {
                    need++;
                }
            }
            for (Seat seat : nextSeats) {
                if (seat.cabin.equals(cabin)) {
                    room++;
                }
            }
            if (need > room) {
                return false;
            }
        }
        aircraft = next;
        seats = nextSeats;
        for (Booking booking : bookings.values()) {
            Seat seat = firstFree(booking.seat.cabin);
            seat.taken = true;
            booking.seat = seat;
        }
        return true;
    }
}
