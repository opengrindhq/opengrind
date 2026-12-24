import java.util.ArrayList;
import java.util.List;

class Solution {
    public int findMinDifference(String[] timePoints) {
        boolean[] seen = new boolean[1440];
        for (String t : timePoints) {
            int minute = Integer.parseInt(t.substring(0, 2)) * 60 + Integer.parseInt(t.substring(3));
            // Two entries at the same minute give a gap of zero.
            if (seen[minute]) return 0;
            seen[minute] = true;
        }
        // Reading the flags from 0 to 1439 gives the times in order.
        List<Integer> marked = new ArrayList<>();
        for (int m = 0; m < 1440; m++) {
            if (seen[m]) marked.add(m);
        }
        // The gap across midnight, from the last marked minute back to the first.
        int wrap = marked.get(0) + 1440 - marked.get(marked.size() - 1);
        int best = wrap;
        for (int i = 1; i < marked.size(); i++) {
            int gap = marked.get(i) - marked.get(i - 1);
            best = Math.min(best, gap);
        }
        return best;
    }
}
