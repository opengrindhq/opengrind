class Solution {
    public int[] getAverages(int[] nums, int k) {
        int n = nums.length;
        int size = 2 * k + 1;
        int[] avgs = new int[n];
        Arrays.fill(avgs, -1);
        // Only centres with k values on each side have an average; the rest stay -1.
        for (int centre = k; centre < n - k; centre++) {
            long window = 0;  // the total can pass 2^31
            for (int j = centre - k; j <= centre + k; j++) {
                window += nums[j];
            }
            avgs[centre] = (int) (window / size);
        }
        return avgs;
    }
}
