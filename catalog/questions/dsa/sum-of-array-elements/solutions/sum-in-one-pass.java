class Solution {
    public int arraySum(int[] nums) {
        int total = 0;
        for (int x : nums) {
            total += x;
        }
        return total;
    }
}
