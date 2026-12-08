class Solution {
    public int minDifference(int[] nums) {
        if (nums.length <= 4) return 0;
        int[] values = nums.clone();
        Arrays.sort(values);
        int n = values.length;
        int best = Integer.MAX_VALUE;
        for (int p = 0; p < 4; p++) {
            best = Math.min(best, values[n - 4 + p] - values[p]);
        }
        return best;
    }
}
