class Solution {
    public boolean check(int[] nums) {
        int n = nums.length;
        for (int shift = 0; shift < n; shift++) {
            int[] rotated = new int[n];
            System.arraycopy(nums, shift, rotated, 0, n - shift);
            System.arraycopy(nums, 0, rotated, n - shift, shift);
            boolean inOrder = true;
            for (int i = 0; i < n - 1; i++) {
                int value = rotated[i];
                int after = rotated[i + 1];
                if (value > after) {
                    inOrder = false;
                    break;
                }
            }
            if (inOrder) {
                return true;
            }
        }
        return false;
    }
}
