import java.util.ArrayDeque;

class RecentCounter {
    private final ArrayDeque<Integer> recent = new ArrayDeque<>();

    public RecentCounter() {}

    public int ping(int t) {
        recent.addLast(t);
        while (recent.peekFirst() < t - 3000) recent.pollFirst();
        return recent.size();
    }
}
