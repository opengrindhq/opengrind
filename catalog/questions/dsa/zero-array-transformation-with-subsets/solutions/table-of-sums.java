class Solution {
    public int minZeroArray(int[] nums, int[][] queries) {
        int n = nums.length;
        // reach[j][s] is true when some choice of queries so far lowers position j by exactly s.
        boolean[][] reach = new boolean[n][];
        for (int j = 0; j < n; j++) {
            reach[j] = new boolean[nums[j] + 1];
            reach[j][0] = true;
        }
        if (allDone(nums, reach)) return 0;
        for (int k = 0; k < queries.length; k++) {
            int left = queries[k][0], right = queries[k][1], val = queries[k][2];
            for (int j = left; j <= right; j++) {
                boolean[] row = reach[j];
                // Downwards, so this query is counted at most once for each position.
                for (int s = nums[j]; s >= val; s--) {
                    int rest = s - val;
                    if (row[rest]) row[s] = true;
                }
            }
            if (allDone(nums, reach)) return k + 1;
        }
        return -1;
    }

    private boolean allDone(int[] nums, boolean[][] reach) {
        for (int j = 0; j < nums.length; j++) {
            if (!reach[j][nums[j]]) return false;
        }
        return true;
    }
}
