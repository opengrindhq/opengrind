class Solution {
    public int countPartitions(int[] nums) {
        int total = 0;
        for (int num : nums) total += num;
        // The difference is the total minus the right sum twice, so it is even exactly when the total is.
        return total % 2 == 0 ? nums.length - 1 : 0;
    }
}
