import java.util.Arrays;

class Solution {
    public int maxFrequencyScore(int[] nums, long k) {
        int[] a = nums.clone();
        Arrays.sort(a);
        int n = a.length;
        long[] prefix = new long[n + 1];
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + a[i];
        int best = 0, left = 0;
        for (int right = 0; right < n; right++) {
            while (true) {
                int mid = (left + right) / 2;
                long target = a[mid];
                long cost = target * (mid - left) - (prefix[mid] - prefix[left])
                          + (prefix[right + 1] - prefix[mid + 1]) - target * (right - mid);
                if (cost <= k) break;
                left++;
            }
            best = Math.max(best, right - left + 1);
        }
        return best;
    }
}
