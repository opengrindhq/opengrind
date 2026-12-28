class Solution {
    public void sortOddEven(int[] nums) {
        int oddEnd = 0;
        for (int i = 0; i < nums.length; i++) {
            int num = nums[i];
            if (num % 2 == 1) {
                int t = nums[oddEnd];
                nums[oddEnd] = nums[i];
                nums[i] = t;
                oddEnd++;
            }
        }
        Arrays.sort(nums, 0, oddEnd);
        for (int i = 0, j = oddEnd - 1; i < j; i++, j--) {
            int t = nums[i];
            nums[i] = nums[j];
            nums[j] = t;
        }
        Arrays.sort(nums, oddEnd, nums.length);
    }
}
