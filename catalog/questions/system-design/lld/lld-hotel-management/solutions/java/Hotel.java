import java.util.List;

/** The class the tests call. It only passes calls along and turns "nothing" into each method's answer. */
class Hotel {
    private final FrontDesk desk;

    public Hotel(int singles, int doubles, int suites) {
        desk = new FrontDesk(singles, doubles, suites);
    }

    public String book(String guest, String roomType, int fromNight, int toNight) {
        Booking booking = desk.book(guest, roomType, fromNight, toNight);
        return booking == null ? "" : booking.id;
    }

    public boolean cancel(String booking) {
        return desk.cancel(booking);
    }

    public int available(String roomType, int fromNight, int toNight) {
        return desk.available(roomType, fromNight, toNight);
    }

    public String roomOf(String booking) {
        return number(desk.roomOf(booking));
    }

    public String checkIn(String booking, int night) {
        return number(desk.checkIn(booking, night));
    }

    public boolean checkOut(String booking, int night) {
        return desk.checkOut(booking, night);
    }

    public boolean markClean(String room) {
        return desk.markClean(room);
    }

    public String roomStatus(String room) {
        return desk.statusOf(room);
    }

    public List<String> freeRooms(String roomType) {
        return desk.freeRooms(roomType);
    }

    public void setRate(String roomType, int centsPerNight) {
        desk.setRate(roomType, centsPerNight);
    }

    public boolean addCharge(String booking, String item, long cents) {
        return desk.addCharge(booking, item, cents);
    }

    public long bill(String booking) {
        return desk.bill(booking);
    }

    public List<String> billLines(String booking) {
        return desk.billLines(booking);
    }

    public boolean extend(String booking, int toNight) {
        return desk.extend(booking, toNight);
    }

    private static String number(Room room) {
        return room == null ? "" : room.number;
    }
}
