class Solution {
    private static final long MOD = 1000000007L;
    private long total;

    public int sumOfPowers(int[] nums, int k) {
        total = 0;
        choose(nums, k, 0, new int[k], 0);
        return (int) total;
    }

    private void choose(int[] nums, int k, int start, int[] group, int size) {
        if (size == k) {
            int[] ordered = group.clone();
            Arrays.sort(ordered);
            int power = Integer.MAX_VALUE;
            for (int i = 0; i < k - 1; i++) power = Math.min(power, ordered[i + 1] - ordered[i]);
            total = (total + power) % MOD;
            return;
        }
        for (int i = start; i < nums.length; i++) {
            group[size] = nums[i];
            choose(nums, k, i + 1, group, size + 1);
        }
    }
}
