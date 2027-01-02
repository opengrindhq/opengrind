class Solution {
    public int[] countZerosBetweenOnes(int[] nums, int[][] queries) {
        int[] result = new int[queries.length];
        for (int k = 0; k < queries.length; k++) {
            int l = queries[k][0], r = queries[k][1];
            boolean seenOne = false;
            int waiting = 0, count = 0;
            for (int i = l; i <= r; i++) {
                int added = 0;
                if (nums[i] == 1) {
                    // Every waiting zero now has a 1 on both sides.
                    added = waiting;
                    count += added;
                    waiting = 0;
                    seenOne = true;
                } else if (seenOne) {
                    waiting++;
                }
            }
            result[k] = count;
        }
        return result;
    }
}
