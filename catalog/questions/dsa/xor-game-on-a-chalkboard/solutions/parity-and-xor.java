class Solution {
    public boolean xorGame(int[] nums) {
        int total = 0;
        for (int x : nums) total ^= x;
        return total == 0 || nums.length % 2 == 0;
    }
}
