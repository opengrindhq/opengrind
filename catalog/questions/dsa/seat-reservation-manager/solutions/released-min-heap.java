class SeatManager {
    // The lowest seat nobody has taken yet, and the seats given back, smallest on top.
    private int nextUntouched = 1;
    private final PriorityQueue<Integer> givenBack = new PriorityQueue<>();

    public SeatManager(int n) {
    }

    public int reserve() {
        if (!givenBack.isEmpty()) {
            return givenBack.poll();
        }
        return nextUntouched++;
    }

    public void unreserve(int seatNumber) {
        givenBack.offer(seatNumber);
    }
}
