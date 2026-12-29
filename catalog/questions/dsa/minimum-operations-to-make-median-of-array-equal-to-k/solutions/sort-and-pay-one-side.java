class Solution {
    public long minOperationsToMakeMedianK(int[] nums, int k) {
        int[] s = nums.clone();
        Arrays.sort(s);
        int n = s.length, m = n / 2;
        boolean down = s[m] > k;
        // Going down, places 0 to m must end at k or less. Going up, places m to the end must end at k or more.
        int first = down ? 0 : m, last = down ? m : n - 1;
        long total = 0;
        for (int i = first; i <= last; i++) {
            int value = s[i];
            // A value already on the right side of k stays where it is.
            int cost = down ? Math.max(0, value - k) : Math.max(0, k - value);
            total += cost;
        }
        return total;
    }
}
