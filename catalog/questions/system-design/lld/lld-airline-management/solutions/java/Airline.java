/** The class the tests call. It only passes calls along and turns "nothing" into each method's answer. */
class Airline {
    private final Schedule schedule = new Schedule();

    public Airline() {
    }

    public boolean addAircraft(String model, int businessRows, int economyRows) {
        return schedule.addAircraft(model, businessRows, economyRows);
    }

    public boolean addFlight(String flight, String model) {
        return schedule.addFlight(flight, model);
    }

    public String book(String flight, String passenger, String cabin) {
        return seatName(schedule.book(flight, passenger, cabin, null));
    }

    public int freeSeats(String flight, String cabin) {
        return schedule.freeCount(flight, cabin);
    }

    public String seatOf(String flight, String passenger) {
        return seatName(schedule.bookingOf(flight, passenger));
    }

    public boolean setFare(String flight, String cabin, String fareType, int cents) {
        return schedule.setFare(flight, cabin, fareType, cents);
    }

    public String bookFare(String flight, String passenger, String cabin, String fareType) {
        return seatName(schedule.book(flight, passenger, cabin, fareType));
    }

    public int farePaid(String flight, String passenger) {
        Booking booking = schedule.bookingOf(flight, passenger);
        return booking == null ? -1 : booking.paid;
    }

    public int cancel(String flight, String passenger) {
        Booking booking = schedule.cancel(flight, passenger);
        return booking == null ? -1 : schedule.refund(booking);
    }

    public int swapAircraft(String flight, String model) {
        return schedule.swapAircraft(flight, model);
    }

    private static String seatName(Booking booking) {
        return booking == null ? "" : booking.seat.name;
    }
}
