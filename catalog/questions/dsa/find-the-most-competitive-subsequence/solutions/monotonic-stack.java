class Solution {
    public int[] mostCompetitive(int[] nums, int k) {
        int[] picks = new int[k];
        int size = 0;
        int n = nums.length;
        for (int i = 0; i < n; i++) {
            while (size > 0 && picks[size - 1] > nums[i] && size - 1 + (n - i) >= k) {
                size--;
            }
            if (size < k) {
                picks[size++] = nums[i];
            }
        }
        return Arrays.copyOf(picks, size);
    }
}
