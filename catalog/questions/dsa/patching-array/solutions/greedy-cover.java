class Solution {
    public int minPatches(int[] nums, int n) {
        // Every value below `missing` can already be made. It can pass 2^31, so use a long.
        long missing = 1;
        int i = 0, patches = 0;
        while (missing <= n) {
            if (i < nums.length && nums[i] <= missing) {
                int x = nums[i];
                missing += x;
                i++;
            } else {
                missing += missing;
                patches++;
            }
        }
        return patches;
    }
}
