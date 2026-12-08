/** The class the tests call. It only passes calls along and turns "nothing" into each method's answer. */
class Locker {
    private final Depot depot;

    public Locker(int small, int medium, int large) {
        depot = new Depot(small, medium, large);
    }

    public String deposit(String parcel, String size, long at) {
        return codeOf(depot.deposit(parcel, size, at));
    }

    public String pickup(String code, long at) {
        Ticket ticket = depot.pickup(code, at);
        return ticket == null ? "" : ticket.parcel;
    }

    public int freeCompartments(String size) {
        return depot.freeCount(size);
    }

    public String whereIs(String code) {
        Ticket ticket = depot.ticketFor(code);
        return ticket == null ? "" : ticket.compartment.name;
    }

    public void setHold(int minutes) {
        depot.setHold(minutes);
    }

    public java.util.List<String> collectExpired(long at) {
        return depot.collectExpired(at);
    }

    public String reissue(String code, long at) {
        return codeOf(depot.reissue(code, at));
    }

    private static String codeOf(Ticket ticket) {
        return ticket == null ? "" : ticket.code;
    }
}
