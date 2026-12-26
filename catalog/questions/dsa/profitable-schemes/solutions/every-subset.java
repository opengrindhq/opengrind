import java.util.ArrayList;
import java.util.List;

class Solution {
    public int profitableSchemes(int n, int minProfit, int[] group, int[] profit) {
        final long MOD = 1_000_000_007L;
        int k = group.length;
        long count = 0;
        // Bit i of mask says whether crime i is in the set.
        for (long mask = 0; mask < (1L << k); mask++) {
            List<Integer> chosen = new ArrayList<>();
            for (int i = 0; i < k; i++)
                if ((mask >> i & 1) == 1) chosen.add(i);
            int members = 0, earned = 0;
            for (int i : chosen) {
                members += group[i];
                earned += profit[i];
            }
            if (members <= n && earned >= minProfit) count++;
        }
        return (int) (count % MOD);
    }
}
