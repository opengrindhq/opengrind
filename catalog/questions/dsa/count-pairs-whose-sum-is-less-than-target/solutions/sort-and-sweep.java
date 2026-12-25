class Solution {
    public int countPairs(int[] nums, int target) {
        int[] values = nums.clone();
        Arrays.sort(values);
        int count = 0;
        int left = 0, right = values.length - 1;
        while (left < right) {
            int partners = right - left; // every position after left, up to right
            int pairSum = values[left] + values[right];
            if (pairSum < target) {
                // Below the target with the largest partner left, so below it with every partner left.
                count += partners;
                left++;
            } else {
                right--;
            }
        }
        return count;
    }
}
