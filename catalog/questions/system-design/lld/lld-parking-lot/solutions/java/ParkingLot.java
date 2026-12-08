/** The class the tests call. It only passes calls along and turns "nothing" into each method's answer. */
class ParkingLot {
    private final Garage garage;
    private final Pricing pricing = new Pricing();
    private final SpotPicker smallestFit = new SmallestFit();
    private final SpotPicker chargerFirst = new ChargerFirst(smallestFit);

    public ParkingLot(int small, int medium, int large) {
        garage = new Garage(small, medium, large);
    }

    public String park(String plate, String size, long at) {
        return spotName(garage.admit(plate, size, at, smallestFit));
    }

    public String parkElectric(String plate, String size, long at) {
        return spotName(garage.admit(plate, size, at, chargerFirst));
    }

    public String leave(String plate, long at) {
        return spotName(garage.release(plate));
    }

    public int freeSpots(String size) {
        return garage.freeCount(size);
    }

    public void setRate(String size, int centsPerHour) {
        pricing.setRate(size, centsPerHour);
    }

    public int fee(String plate, long at) {
        Ticket ticket = garage.ticketOf(plate);
        return ticket == null ? -1 : pricing.fee(ticket, at);
    }

    public void addCharger(String spot) {
        garage.addCharger(spot);
    }

    private static String spotName(Ticket ticket) {
        return ticket == null ? "" : ticket.spot.name;
    }
}
