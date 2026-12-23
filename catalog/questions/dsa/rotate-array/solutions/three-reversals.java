class Solution {
    public void rotate(int[] nums, int k) {
        int n = nums.length;
        k %= n;  // full turns change nothing
        reverseRange(nums, 0, n - 1);  // the last k values come to the front, backwards
        reverseRange(nums, 0, k - 1);
        reverseRange(nums, k, n - 1);
    }

    private void reverseRange(int[] nums, int start, int end) {
        int i = start, j = end;
        while (i < j) {
            int tmp = nums[i];
            nums[i] = nums[j];
            nums[j] = tmp;
            i++;
            j--;
        }
    }
}
