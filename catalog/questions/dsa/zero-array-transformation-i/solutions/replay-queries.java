class Solution {
    public boolean isZeroArray(int[] nums, int[][] queries) {
        int[] values = nums.clone();
        for (int[] q : queries) {
            int l = q[0], r = q[1];
            for (int i = l; i <= r; i++) {
                if (values[i] > 0) values[i] -= 1;
            }
        }
        for (int v : values) {
            if (v != 0) return false;
        }
        return true;
    }
}
