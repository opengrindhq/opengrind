import java.util.ArrayList;
import java.util.List;

class Solution {
    public int minOperations(String s1, String s2, int x) {
        List<Integer> diffs = new ArrayList<>();
        for (int i = 0; i < s1.length(); i++) {
            if (s1.charAt(i) != s2.charAt(i)) diffs.add(i);
        }
        if (diffs.size() % 2 == 1) return -1;
        return cheapest(diffs, x);
    }

    // The least cost that clears every difference in `rest`.
    private int cheapest(List<Integer> rest, int x) {
        if (rest.isEmpty()) return 0;
        int first = rest.get(0);
        int best = -1;
        for (int i = 1; i < rest.size(); i++) {
            int partner = rest.get(i);
            int cost = Math.min(x, partner - first);
            List<Integer> others = new ArrayList<>();
            for (int j = 1; j < rest.size(); j++) {
                if (j != i) others.add(rest.get(j));
            }
            int after = cheapest(others, x);
            int total = cost + after;
            if (best == -1 || total < best) best = total;
        }
        return best;
    }
}
