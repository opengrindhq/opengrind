class Solution {
    public int minZeroArray(int[] nums, int[][] queries) {
        int n = nums.length;
        // reach[j] has bit s set when some choice of queries so far lowers position j by exactly s.
        java.math.BigInteger[] reach = new java.math.BigInteger[n];
        for (int j = 0; j < n; j++) reach[j] = java.math.BigInteger.ONE;
        if (allDone(nums, reach)) return 0;
        for (int k = 0; k < queries.length; k++) {
            int left = queries[k][0], right = queries[k][1], val = queries[k][2];
            for (int j = left; j <= right; j++) {
                java.math.BigInteger skip = reach[j];
                java.math.BigInteger take = reach[j].shiftLeft(val);
                reach[j] = skip.or(take);
            }
            if (allDone(nums, reach)) return k + 1;
        }
        return -1;
    }

    private boolean allDone(int[] nums, java.math.BigInteger[] reach) {
        for (int j = 0; j < nums.length; j++) {
            if (!reach[j].testBit(nums[j])) return false;
        }
        return true;
    }
}
