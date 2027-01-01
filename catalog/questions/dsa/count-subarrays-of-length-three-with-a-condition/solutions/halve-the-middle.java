class Solution {
    public int countSubarrays(int[] nums) {
        int count = 0;
        for (int i = 0; i + 2 < nums.length; i++) {
            int first = nums[i], middle = nums[i + 1], third = nums[i + 2];
            int ends = first + third;
            double half = middle / 2.0;  // the exact half: 3 gives 1.5, which no sum of integers equals
            if (ends == half) count++;
        }
        return count;
    }
}
