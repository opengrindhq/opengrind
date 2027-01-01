import java.util.ArrayList;
import java.util.List;

class Solution {
    public int countPartitions(int[] nums, int k) {
        final long MOD = 1_000_000_007L;
        int n = nums.length;
        long great = 0;
        for (long mask = 0; mask < (1L << n); mask++) {
            // Bit i of mask says whether nums[i] is in group one.
            List<Integer> first = new ArrayList<>();
            List<Integer> second = new ArrayList<>();
            for (int i = 0; i < n; i++) {
                if ((mask >> i & 1) == 1) first.add(nums[i]);
                else second.add(nums[i]);
            }
            long firstSum = 0, secondSum = 0;
            for (int v : first) firstSum += v;
            for (int v : second) secondSum += v;
            long smaller = Math.min(firstSum, secondSum);
            if (smaller >= k) great++;  // both groups reach k
        }
        return (int) (great % MOD);
    }
}
