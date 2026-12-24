import java.util.ArrayList;
import java.util.List;

class HitCounter {
    private final List<Integer> hits = new ArrayList<>();  // every hit ever recorded

    public void hit(int timestamp) {
        hits.add(timestamp);
    }

    public int getHits(int timestamp) {
        int cutoff = timestamp - 300;  // a hit at or before this second is too old
        int count = 0;
        for (int t : hits) {
            if (cutoff < t && t <= timestamp) count++;
        }
        return count;
    }
}
