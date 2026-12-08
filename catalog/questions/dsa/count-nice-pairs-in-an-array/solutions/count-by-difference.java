import java.util.HashMap;
import java.util.Map;

class Solution {
    public int countNicePairs(int[] nums) {
        final long MOD = 1000000007L;
        Map<Long, Long> counts = new HashMap<>();
        for (int value : nums) {
            // Digit reversal of the value, leading zeros dropped.
            long x = value, r = 0, t = x;
            while (t > 0) {
                r = r * 10 + t % 10;
                t /= 10;
            }
            counts.merge(x - r, 1L, Long::sum);
        }
        long total = 0;
        for (long c : counts.values()) {
            total = (total + c * (c - 1) / 2) % MOD;
        }
        return (int) total;
    }
}
