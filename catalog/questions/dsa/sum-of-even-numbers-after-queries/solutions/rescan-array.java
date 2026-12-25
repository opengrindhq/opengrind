class Solution {
    public int[] sumEvenAfterQueries(int[] nums, int[][] queries) {
        int[] result = new int[queries.length];
        for (int i = 0; i < queries.length; i++) {
            int val = queries[i][0];
            int idx = queries[i][1];
            nums[idx] += val;
            int total = 0;
            for (int x : nums) {
                if (x % 2 == 0) {
                    total += x;
                }
            }
            result[i] = total;
        }
        return result;
    }
}
