class Solution {
    public int findFinalValue(int[] nums, int original) {
        while (contains(nums, original)) {
            original *= 2;
        }
        return original;
    }

    private boolean contains(int[] nums, int value) {
        for (int x : nums) {
            if (x == value) {
                return true;
            }
        }
        return false;
    }
}
