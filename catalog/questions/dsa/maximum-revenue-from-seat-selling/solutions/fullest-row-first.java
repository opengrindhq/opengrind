class Solution {
    public int maxRevenue(int[] vacantSeats, int fans) {
        PriorityQueue<Integer> heap = new PriorityQueue<>(Collections.reverseOrder());
        for (int seats : vacantSeats) {
            if (seats > 0) heap.add(seats);
        }
        long total = 0;
        for (int i = 0; i < fans; i++) {
            int seats = heap.poll();
            total += seats;
            if (seats > 1) heap.add(seats - 1);
        }
        return (int) total;
    }
}
