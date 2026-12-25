class Solution {
    public int[] getAverages(int[] nums, int k) {
        int n = nums.length;
        long size = 2L * k + 1;
        int[] avgs = new int[n];
        Arrays.fill(avgs, -1);
        if (size > n) {
            return avgs;
        }
        // The total can pass 2^31, so it is kept in a long.
        long window = 0;
        for (int j = 0; j < size; j++) {
            window += nums[j];
        }
        avgs[k] = (int) (window / size);
        for (int centre = k + 1; centre < n - k; centre++) {
            int entering = nums[centre + k];
            int leaving = nums[centre - k - 1];
            window += entering - leaving;
            avgs[centre] = (int) (window / size);
        }
        return avgs;
    }
}
