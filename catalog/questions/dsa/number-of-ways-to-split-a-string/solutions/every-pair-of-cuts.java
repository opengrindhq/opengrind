import java.util.ArrayList;
import java.util.List;

class Solution {
    public int numWays(String s) {
        final long MOD = 1_000_000_007L;
        int n = s.length();
        long count = 0;
        // cut1 is the position the first cut falls right after, and cut2 the same for the second cut.
        for (int cut1 = 0; cut1 < n - 2; cut1++) {
            int left = onesIn(s, 0, cut1 + 1);
            List<Integer> works = new ArrayList<>();
            for (int cut2 = cut1 + 1; cut2 < n - 1; cut2++) {
                int middle = onesIn(s, cut1 + 1, cut2 + 1);
                int right = onesIn(s, cut2 + 1, n);
                if (middle == left && right == left) works.add(cut2);
            }
            count += works.size();
        }
        return (int) (count % MOD);
    }

    private int onesIn(String s, int from, int to) {
        int held = 0;
        for (int i = from; i < to; i++) {
            if (s.charAt(i) == '1') held++;
        }
        return held;
    }
}
