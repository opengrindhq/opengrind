class Solution {
    public int specialArray(int[] nums) {
        int n = nums.length;
        for (int x = n; x >= 0; x--) {
            int reached = 0;  // values at least x
            for (int v : nums) {
                if (v >= x) reached++;
            }
            if (reached == x) return x;
        }
        return -1;
    }
}
