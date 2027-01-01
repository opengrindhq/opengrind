class Solution {
    public int[] solveQueries(int[] nums, int[] queries) {
        int n = nums.length;
        int[] answers = new int[queries.length];
        for (int k = 0; k < queries.length; k++) {
            int q = queries[k];
            int best = -1;
            for (int j = 0; j < n; j++) {
                if (j == q || nums[j] != nums[q]) continue;
                int straight = Math.abs(j - q);
                int around = n - straight;
                int gap = Math.min(straight, around);
                if (best == -1 || gap < best) best = gap;
            }
            answers[k] = best;
        }
        return answers;
    }
}
