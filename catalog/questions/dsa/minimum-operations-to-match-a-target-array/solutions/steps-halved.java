class Solution {
    public long minimumOperations(int[] nums, int[] target) {
        long total = 0, prev = 0;
        for (int i = 0; i < nums.length; i++) {
            long d = (long) target[i] - nums[i];
            total += Math.abs(d - prev);
            prev = d;
        }
        total += Math.abs(prev);
        return total / 2;
    }
}
