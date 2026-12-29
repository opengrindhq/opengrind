class Solution {
    public int numOfPairs(String[] nums, String target) {
        int total = 0;
        for (int i = 0; i < nums.length; i++) {
            for (int j = 0; j < nums.length; j++) {
                if (i != j) {
                    String joined = nums[i] + nums[j];
                    if (joined.equals(target)) total++;
                }
            }
        }
        return total;
    }
}
