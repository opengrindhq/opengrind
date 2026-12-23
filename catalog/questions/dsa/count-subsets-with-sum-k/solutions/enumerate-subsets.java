import java.util.ArrayList;
import java.util.List;

class Solution {
    public int countSubsets(int[] arr, int k) {
        final long MOD = 1000000007L;
        // Only short lists can finish, so 62 bits are plenty.
        int n = Math.min(arr.length, 62);
        long choices = 1L << n;
        long count = 0;
        for (long mask = 0; mask < choices; mask++) {
            // Each bit of mask says whether that position is in the subset.
            List<Integer> chosen = new ArrayList<>();
            for (int i = 0; i < n; i++)
                if ((mask >> i & 1) == 1) chosen.add(i);
            int s = 0;
            for (int i : chosen) s += arr[i];
            if (s == k) count++;
        }
        return (int) (count % MOD);
    }
}
