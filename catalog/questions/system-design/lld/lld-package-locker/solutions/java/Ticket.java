class Ticket {
    final String parcel;
    final Compartment compartment;
    final long since;
    String code = "";

    Ticket(String parcel, Compartment compartment, long since) {
        this.parcel = parcel;
        this.compartment = compartment;
        this.since = since;
    }
}
