class Solution {
    public long[] minOperations(int[] nums, int[] queries) {
        long[] answers = new long[queries.length];
        for (int j = 0; j < queries.length; j++) {
            int target = queries[j];
            long steps = 0;
            for (int value : nums) steps += Math.abs(value - target);
            answers[j] = steps;
        }
        return answers;
    }
}
