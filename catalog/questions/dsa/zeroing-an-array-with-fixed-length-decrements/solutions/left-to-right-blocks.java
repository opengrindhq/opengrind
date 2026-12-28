class Solution {
    public boolean checkArray(int[] nums, int k) {
        int n = nums.length;
        // ends[i]: how many blocks stop just before position i (they started k positions earlier).
        int[] ends = new int[n + 1];
        int cur = 0;
        for (int i = 0; i < n; i++) {
            int covering = cur - ends[i];
            int need = nums[i] - covering;
            if (need < 0) return false;
            if (need > 0) {
                if (i + k > n) return false;
                ends[i + k] += need;
            }
            cur = covering + need;
        }
        return true;
    }
}
