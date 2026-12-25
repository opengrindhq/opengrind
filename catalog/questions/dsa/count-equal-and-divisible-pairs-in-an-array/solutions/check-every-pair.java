class Solution {
    public int countPairs(int[] nums, int k) {
        int count = 0;
        for (int i = 0; i < nums.length; i++) {
            for (int j = i + 1; j < nums.length; j++) {
                int product = i * j;
                int remainder = product % k;
                boolean passes = nums[i] == nums[j] && remainder == 0;
                if (passes) count++;
            }
        }
        return count;
    }
}
