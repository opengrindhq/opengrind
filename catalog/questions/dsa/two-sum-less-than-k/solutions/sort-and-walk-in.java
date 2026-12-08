class Solution {
    public int twoSumLessThanK(int[] nums, int k) {
        int[] values = nums.clone();
        Arrays.sort(values);
        int lo = 0, hi = values.length - 1;
        int best = -1;
        while (lo < hi) {
            int total = values[lo] + values[hi];
            if (total < k) {
                best = Math.max(best, total);
                lo++;
            } else {
                hi--;
            }
        }
        return best;
    }
}
