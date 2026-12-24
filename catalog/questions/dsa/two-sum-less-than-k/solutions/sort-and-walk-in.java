class Solution {
    public int twoSumLessThanK(int[] nums, int k) {
        int[] values = nums.clone();
        Arrays.sort(values);
        int lo = 0, hi = values.length - 1;
        int best = -1;
        while (lo < hi) {
            int small = values[lo], large = values[hi];
            int total = small + large;
            if (total < k) {
                // large is the biggest partner left, so small can do no better.
                best = Math.max(best, total);
                lo++;
            } else {
                // small is the smallest partner left, so large is too big for every number left.
                hi--;
            }
        }
        return best;
    }
}
