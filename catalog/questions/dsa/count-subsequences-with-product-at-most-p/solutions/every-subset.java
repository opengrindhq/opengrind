import java.util.ArrayList;
import java.util.List;

class Solution {
    public int countProductSubsequences(int[] nums, int p) {
        final long MOD = 1000000007L;
        // Only short lists can finish, so 62 bits are plenty.
        int n = Math.min(nums.length, 62);
        long count = 0;
        for (long mask = 1; mask < (1L << n); mask++) {
            // Each bit of mask says whether that position is taken. Starting at 1 leaves out the empty choice.
            List<Integer> chosen = new ArrayList<>();
            long product = 1;
            for (int i = 0; i < n; i++) {
                if (((mask >> i) & 1) == 1) {
                    chosen.add(i);
                    // Past p the exact product doesn't matter, so hold it at p + 1 and it can't overflow.
                    product = Math.min(product * nums[i], (long) p + 1);
                }
            }
            if (product <= p) count++;
        }
        return (int) (count % MOD);
    }
}
