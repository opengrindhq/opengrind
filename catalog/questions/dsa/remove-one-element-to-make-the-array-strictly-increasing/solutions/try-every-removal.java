class Solution {
    public boolean canBeIncreasing(int[] nums) {
        for (int skip = 0; skip < nums.length; skip++) {
            int[] rest = new int[nums.length - 1];
            for (int i = 0; i < rest.length; i++) {
                rest[i] = i < skip ? nums[i] : nums[i + 1];
            }
            if (strictlyIncreasing(rest)) {
                return true;
            }
        }
        return false;
    }

    private boolean strictlyIncreasing(int[] rest) {
        for (int j = 1; j < rest.length; j++) {
            if (rest[j - 1] >= rest[j]) {
                return false;
            }
        }
        return true;
    }
}
