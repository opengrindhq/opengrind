class Registration {
    final String id;
    final String attendee;
    final Event event;
    final String kind;
    final int price;
    final String seat;
    boolean active = true;

    Registration(String id, String attendee, Event event, String kind, int price, String seat) {
        this.id = id;
        this.attendee = attendee;
        this.event = event;
        this.kind = kind;
        this.price = price;
        this.seat = seat;
    }
}
