class Solution {
    public int[] findKDistantIndices(int[] nums, int key, int k) {
        int n = nums.length;
        int[] answer = new int[n];
        int count = 0;
        for (int i = 0; i < n; i++) {
            int start = Math.max(0, i - k);
            int end = Math.min(n - 1, i + k);
            for (int j = start; j <= end; j++) {
                if (nums[j] == key) {
                    answer[count++] = i;
                    break;
                }
            }
        }
        return Arrays.copyOf(answer, count);
    }
}
