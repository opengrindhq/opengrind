import java.util.HashMap;
import java.util.Map;

class Solution {
    public int countNicePairs(int[] nums) {
        final long MOD = 1000000007L;
        // Only positions with equal keys, nums[i] - rev(nums[i]), pair up.
        long[] keys = new long[nums.length];
        for (int i = 0; i < nums.length; i++) {
            // Read the digits from the back, so leading zeros never appear.
            long x = nums[i], reversedX = 0, rest = x;
            while (rest > 0) {
                reversedX = reversedX * 10 + rest % 10;
                rest /= 10;
            }
            long key = x - reversedX;
            keys[i] = key;
        }

        Map<Long, Long> counts = new HashMap<>();
        for (long key : keys) counts.merge(key, 1L, Long::sum);
        long total = 0;
        for (long size : counts.values()) {
            long pairs = size * (size - 1) / 2;
            total = (total + pairs) % MOD;
        }
        return (int) total;
    }
}
