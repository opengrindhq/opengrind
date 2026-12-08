import java.util.PriorityQueue;

class SmallestInfiniteSet {
    private int nextFree = 1;  // smallest number never taken out of the infinite set
    // Numbers put back and not yet taken out, smallest on top.
    private final PriorityQueue<Integer> back = new PriorityQueue<>();
    private final boolean[] inBack = new boolean[1001];  // the same numbers, for a quick duplicate check

    public int popSmallest() {
        if (!back.isEmpty()) {
            int num = back.poll();
            inBack[num] = false;
            return num;
        }
        return nextFree++;
    }

    public void addBack(int num) {
        if (num < nextFree && !inBack[num]) {
            back.offer(num);
            inBack[num] = true;
        }
    }
}
