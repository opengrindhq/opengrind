class Booking {
    final String passenger;
    Seat seat;
    final String fareType;
    final int paid;

    Booking(String passenger, Seat seat, String fareType, int paid) {
        this.passenger = passenger;
        this.seat = seat;
        this.fareType = fareType;
        this.paid = paid;
    }
}
