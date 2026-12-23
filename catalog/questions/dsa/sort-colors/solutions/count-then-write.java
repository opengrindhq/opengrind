class Solution {
    public void sortColors(int[] nums) {
        int[] counts = new int[3];
        for (int value : nums) {
            counts[value]++;
        }
        int k = 0;
        for (int value = 0; value < 3; value++) {
            for (int c = 0; c < counts[value]; c++) {
                nums[k] = value;
                k++;
            }
        }
    }
}
