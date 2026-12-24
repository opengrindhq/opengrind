class SeatManager {
    // One flag per seat, indexed by seat number.
    private final boolean[] taken;

    public SeatManager(int n) {
        taken = new boolean[n + 1];
    }

    public int reserve() {
        int seat = 1;
        while (taken[seat]) {
            seat++;
        }
        taken[seat] = true;
        return seat;
    }

    public void unreserve(int seatNumber) {
        taken[seatNumber] = false;
    }
}
