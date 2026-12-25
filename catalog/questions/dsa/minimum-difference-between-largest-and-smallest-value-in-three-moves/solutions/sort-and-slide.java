class Solution {
    public int minDifference(int[] nums) {
        int n = nums.length;
        if (n <= 4) return 0; // at most one value is left unchanged
        int[] values = nums.clone();
        Arrays.sort(values);
        int best = values[n - 1] - values[0];
        for (int bottom = 0; bottom < 4; bottom++) {
            int top = 3 - bottom; // the moves not used at the bottom are used at the top
            int last = n - 1 - top;
            int low = values[bottom];
            int high = values[last];
            int gap = high - low;
            best = Math.min(best, gap);
        }
        return best;
    }
}
