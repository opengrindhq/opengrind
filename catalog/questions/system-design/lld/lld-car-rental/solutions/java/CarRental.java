/** The class the tests call. It only passes calls along and turns "nothing" into each method's answer. */
class CarRental {
    private final Fleet fleet = new Fleet();
    private final Bookings bookings = new Bookings(fleet);
    private final Pricing pricing = new Pricing();

    public CarRental() {
    }

    public boolean addCar(String plate, String carClass, String branch) {
        return fleet.add(plate, carClass, branch);
    }

    public String reserve(String customer, String carClass, String branch, int start, int end) {
        Reservation reservation = bookings.reserve(customer, carClass, branch, start, end);
        return reservation == null ? "" : reservation.id;
    }

    public boolean cancel(String reservation) {
        return bookings.cancel(reservation);
    }

    public int available(String carClass, String branch, int start, int end) {
        return fleet.freeCars(carClass, branch, start, end).size();
    }

    public void setRate(String carClass, long centsPerDay) {
        pricing.setRate(carClass, centsPerDay);
    }

    public long quote(String reservation) {
        Reservation found = bookings.get(reservation);
        if (found == null || Reservation.CANCELLED.equals(found.state)) {
            return -1;
        }
        return pricing.quote(found.car.carClass, found.start, found.end);
    }

    public void setWeekendPercent(int percent) {
        pricing.setWeekendPercent(percent);
    }

    public void setLongStay(int minDays, int percentOff) {
        pricing.setLongStay(minDays, percentOff);
    }

    public String pickUp(String reservation, int day) {
        return bookings.pickUp(reservation, day);
    }

    public boolean returnCar(String reservation, String branch) {
        return bookings.returnCar(reservation, branch);
    }

    public String location(String plate) {
        return fleet.locationOf(plate);
    }
}
