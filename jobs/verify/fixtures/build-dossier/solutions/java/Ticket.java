class Ticket {
    final String plate;
    final Spot spot;
    final long since;

    Ticket(String plate, Spot spot, long since) {
        this.plate = plate;
        this.spot = spot;
        this.since = since;
    }
}
