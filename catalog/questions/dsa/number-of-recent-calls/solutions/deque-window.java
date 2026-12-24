import java.util.ArrayDeque;

class RecentCounter {
    // The times still in range, oldest at the front.
    private final ArrayDeque<Integer> recent = new ArrayDeque<>();

    public RecentCounter() {}

    public int ping(int t) {
        int start = t - 3000;  // the oldest time that still counts
        recent.addLast(t);
        while (recent.peekFirst() < start) recent.pollFirst();
        int count = recent.size();
        return count;
    }
}
