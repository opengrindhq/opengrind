class Solution {
    public long minOperationsToMakeMedianK(int[] nums, int k) {
        int[] s = nums.clone();
        Arrays.sort(s);
        int n = s.length, m = n / 2;
        // The median is s[m]. Only the side of it that is on the wrong side of k has to move.
        long total = 0;
        if (s[m] > k) {
            for (int i = 0; i <= m; i++) total += Math.max(0, s[i] - k);
        } else if (s[m] < k) {
            for (int i = m; i < n; i++) total += Math.max(0, k - s[i]);
        }
        return total;
    }
}
