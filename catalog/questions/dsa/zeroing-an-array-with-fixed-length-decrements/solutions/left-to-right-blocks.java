class Solution {
    public boolean checkArray(int[] nums, int k) {
        int n = nums.length;
        int[] ends = new int[n + 1];
        int cur = 0;
        for (int i = 0; i < n; i++) {
            cur -= ends[i];
            int need = nums[i] - cur;
            if (need < 0) return false;
            if (need > 0) {
                if (i + k > n) return false;
                cur += need;
                ends[i + k] += need;
            }
        }
        return true;
    }
}
