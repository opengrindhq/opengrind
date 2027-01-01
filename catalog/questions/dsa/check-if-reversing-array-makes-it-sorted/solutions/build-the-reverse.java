class Solution {
    public boolean canReverseSort(int[] nums) {
        int[] backwards = new int[nums.length];
        for (int at = nums.length - 1; at >= 0; at--) {
            backwards[nums.length - 1 - at] = nums[at];
        }

        for (int i = 1; i < backwards.length; i++) {
            int before = backwards[i - 1];
            int after = backwards[i];
            if (after < before) return false;
        }
        return true;
    }
}
