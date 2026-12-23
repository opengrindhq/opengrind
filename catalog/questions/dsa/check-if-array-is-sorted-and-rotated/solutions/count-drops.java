class Solution {
    public boolean check(int[] nums) {
        int n = nums.length;
        int drops = 0;
        for (int i = 0; i < n; i++) {
            // After the last value comes the first one: the list is read as a circle.
            int j = (i + 1) % n;
            int value = nums[i];
            int after = nums[j];
            if (value > after) {
                drops++;
            }
        }
        return drops <= 1;
    }
}
