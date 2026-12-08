import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/** Applies every rule about rooms and bookings, and hands back objects or null. */
class FrontDesk {
    /** In number order, so the first match is the lowest number. */
    private final List<Room> rooms = new ArrayList<>();
    private final Map<String, Room> byNumber = new HashMap<>();
    private final Reservations reservations = new Reservations();
    private final Rates rates = new Rates();

    FrontDesk(int singles, int doubles, int suites) {
        addRooms("single", 1, singles);
        addRooms("double", 2, doubles);
        addRooms("suite", 3, suites);
    }

    private void addRooms(String kind, int floor, int count) {
        for (int n = 1; n <= count; n++) {
            Room room = new Room(String.valueOf(floor * 100 + n), kind);
            rooms.add(room);
            byNumber.put(room.number, room);
        }
    }

    private static boolean validStay(String kind, int start, int end) {
        return Room.TYPES.contains(kind) && start >= 0 && start < end;
    }

    Booking book(String guest, String kind, int start, int end) {
        if (guest.isEmpty() || !validStay(kind, start, end)) {
            return null;
        }
        for (Room room : rooms) {
            if (room.kind.equals(kind) && reservations.isFree(room, start, end)) {
                return reservations.create(guest, room, start, end);
            }
        }
        return null;
    }

    int available(String kind, int start, int end) {
        if (!validStay(kind, start, end)) {
            return 0;
        }
        int count = 0;
        for (Room room : rooms) {
            if (room.kind.equals(kind) && reservations.isFree(room, start, end)) {
                count++;
            }
        }
        return count;
    }

    boolean cancel(String bookingId) {
        Booking booking = reservations.get(bookingId);
        if (booking == null || !Booking.BOOKED.equals(booking.state)) {
            return false;
        }
        booking.state = Booking.CANCELLED;
        return true;
    }

    Room roomOf(String bookingId) {
        Booking booking = reservations.get(bookingId);
        return booking == null || Booking.CANCELLED.equals(booking.state) ? null : booking.room;
    }

    Room checkIn(String bookingId, int night) {
        Booking booking = reservations.get(bookingId);
        if (booking == null || !Booking.BOOKED.equals(booking.state) || night < booking.start || night >= booking.end) {
            return null;
        }
        if (!booking.room.ready()) {
            return null;
        }
        booking.room.occupy();
        booking.state = Booking.IN;
        booking.checkedIn = night;
        return booking.room;
    }

    boolean checkOut(String bookingId, int night) {
        Booking booking = reservations.get(bookingId);
        if (booking == null || !Booking.IN.equals(booking.state) || night <= booking.checkedIn || night > booking.end) {
            return false;
        }
        booking.room.vacate();
        booking.state = Booking.OUT;
        booking.checkedOut = night;
        booking.bill = new Bill(night - booking.checkedIn, rates.of(booking.room.kind), new ArrayList<>(booking.charges));
        return true;
    }

    boolean markClean(String number) {
        Room room = byNumber.get(number);
        return room != null && room.clean();
    }

    String statusOf(String number) {
        Room room = byNumber.get(number);
        return room == null ? "" : room.status;
    }

    List<String> freeRooms(String kind) {
        List<String> numbers = new ArrayList<>();
        for (Room room : rooms) {
            if (room.kind.equals(kind) && room.ready()) {
                numbers.add(room.number);
            }
        }
        return numbers;
    }

    void setRate(String kind, int cents) {
        rates.setRate(kind, cents);
    }

    boolean addCharge(String bookingId, String item, long cents) {
        Booking booking = reservations.get(bookingId);
        if (booking == null || !Booking.IN.equals(booking.state) || item.isEmpty() || cents <= 0) {
            return false;
        }
        booking.charges.add(new Charge(item, cents));
        return true;
    }

    long bill(String bookingId) {
        Booking booking = reservations.get(bookingId);
        return booking == null || booking.bill == null ? -1 : booking.bill.total();
    }

    List<String> billLines(String bookingId) {
        Booking booking = reservations.get(bookingId);
        return booking == null || booking.bill == null ? new ArrayList<>() : booking.bill.lines();
    }

    boolean extend(String bookingId, int end) {
        Booking booking = reservations.get(bookingId);
        if (booking == null || end <= booking.end) {
            return false;
        }
        if (!Booking.BOOKED.equals(booking.state) && !Booking.IN.equals(booking.state)) {
            return false;
        }
        if (!reservations.isFree(booking.room, booking.end, end)) {
            return false;
        }
        booking.end = end;
        return true;
    }
}
