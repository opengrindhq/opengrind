class Solution {
    public int countPairs(int[] nums, int target) {
        int[] values = nums.clone();
        Arrays.sort(values);
        int count = 0;
        int left = 0, right = values.length - 1;
        while (left < right) {
            if (values[left] + values[right] < target) {
                count += right - left;
                left++;
            } else {
                right--;
            }
        }
        return count;
    }
}
