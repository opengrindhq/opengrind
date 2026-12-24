import java.util.HashSet;
import java.util.PriorityQueue;
import java.util.Set;

class SmallestInfiniteSet {
    private int nextFree = 1;  // smallest number never taken out of the infinite set
    // Numbers put back and not yet taken out, smallest on top.
    private final PriorityQueue<Integer> back = new PriorityQueue<>();
    private final Set<Integer> inBack = new HashSet<>();  // the same numbers, for a quick duplicate check

    public int popSmallest() {
        if (!back.isEmpty()) {
            int num = back.poll();
            inBack.remove(num);
            return num;
        }
        return nextFree++;
    }

    public void addBack(int num) {
        if (num < nextFree && !inBack.contains(num)) {
            back.offer(num);
            inBack.add(num);
        }
    }
}
