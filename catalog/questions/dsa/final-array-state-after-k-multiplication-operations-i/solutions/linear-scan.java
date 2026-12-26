class Solution {
    public int[] getFinalState(int[] nums, int k, int multiplier) {
        int[] res = nums.clone();
        for (int op = 0; op < k; op++) {
            int min_idx = 0;
            for (int i = 1; i < res.length; i++) {
                if (res[i] < res[min_idx]) {  // strictly smaller, so a tie keeps the earlier index
                    min_idx = i;
                }
            }
            res[min_idx] *= multiplier;
        }
        return res;
    }
}
