class Solution {
    public boolean kLengthApart(int[] nums, int k) {
        int last = -1;
        for (int i = 0; i < nums.length; i++) {
            if (nums[i] == 1) {
                // Zeros between this 1 and the previous one: their positions minus one.
                if (last >= 0 && i - last - 1 < k) {
                    return false;
                }
                last = i;
            }
        }
        return true;
    }
}
