class Solution {
    public int maximumKToSort(int[] nums) {
        int mask = -1;
        boolean moved = false;
        for (int i = 0; i < nums.length; i++) {
            if (nums[i] != i) {
                mask &= nums[i];
                moved = true;
            }
        }
        return moved ? mask : 0;
    }
}
