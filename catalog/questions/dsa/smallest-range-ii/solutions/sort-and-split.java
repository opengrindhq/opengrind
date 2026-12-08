class Solution {
    public int smallestRangeIi(int[] nums, int k) {
        int[] values = nums.clone();
        Arrays.sort(values);
        int n = values.length;
        int best = values[n - 1] - values[0];
        for (int i = 0; i + 1 < n; i++) {
            int low = Math.min(values[0] + k, values[i + 1] - k);
            int high = Math.max(values[i] + k, values[n - 1] - k);
            best = Math.min(best, high - low);
        }
        return best;
    }
}
