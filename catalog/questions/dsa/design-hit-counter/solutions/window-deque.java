import java.util.ArrayDeque;

class HitCounter {
    private final ArrayDeque<Integer> hits = new ArrayDeque<>();  // hits in arrival order, oldest at the front

    public void hit(int timestamp) {
        hits.addLast(timestamp);
    }

    public int getHits(int timestamp) {
        int cutoff = timestamp - 300;  // a hit at or before this second is too old
        while (!hits.isEmpty() && hits.peekFirst() <= cutoff) {
            hits.pollFirst();
        }
        int count = hits.size();
        return count;
    }
}
