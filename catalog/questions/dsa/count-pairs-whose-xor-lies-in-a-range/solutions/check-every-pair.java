class Solution {
    public int countPairs(int[] nums, int low, int high) {
        int n = nums.length;
        int count = 0;
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                int value = nums[i] ^ nums[j];
                if (low <= value && value <= high) count++;
            }
        }
        return count;
    }
}
