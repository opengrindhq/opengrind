import java.util.Arrays;

class Solution {
    public int maxFrequencyScore(int[] nums, long k) {
        int[] a = nums.clone();
        Arrays.sort(a);
        int n = a.length;
        int best = 0;
        for (int left = 0; left < n; left++) {
            int size = 0;
            for (int right = left; right < n; right++) {
                // The cheapest level for a[left..right] is its middle value.
                long target = a[(left + right) / 2];
                long cost = 0;
                for (int i = left; i <= right; i++) cost += Math.abs(a[i] - target);
                if (cost > k) break;  // a wider group never costs less
                size = right - left + 1;
            }
            best = Math.max(best, size);
        }
        return best;
    }
}
