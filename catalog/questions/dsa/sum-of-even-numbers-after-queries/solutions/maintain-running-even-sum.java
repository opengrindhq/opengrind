class Solution {
    public int[] sumEvenAfterQueries(int[] nums, int[][] queries) {
        int evenSum = 0;
        for (int x : nums) {
            if (x % 2 == 0) {
                evenSum += x;
            }
        }

        int[] result = new int[queries.length];
        for (int i = 0; i < queries.length; i++) {
            int val = queries[i][0];
            int idx = queries[i][1];
            int oldVal = nums[idx];

            if (oldVal % 2 == 0) {
                evenSum -= oldVal;
            }

            int newVal = oldVal + val;
            nums[idx] = newVal;

            if (newVal % 2 == 0) {
                evenSum += newVal;
            }

            result[i] = evenSum;
        }

        return result;
    }
}
