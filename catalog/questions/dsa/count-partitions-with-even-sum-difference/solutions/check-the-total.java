class Solution {
    public int countPartitions(int[] nums) {
        int total = 0;
        for (int x : nums) total += x;
        // The difference is the total minus twice the right sum, so its parity is the total's parity.
        return total % 2 == 0 ? nums.length - 1 : 0;
    }
}
