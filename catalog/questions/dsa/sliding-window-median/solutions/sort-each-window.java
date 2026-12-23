class Solution {
    public double[] medianSlidingWindow(int[] nums, int k) {
        double[] out = new double[nums.length - k + 1];
        int mid = k / 2;
        for (int start = 0; start < out.length; start++) {
            int end = start + k - 1;  // the window is start..end
            int[] window = Arrays.copyOfRange(nums, start, end + 1);
            Arrays.sort(window);
            double median;
            if (k % 2 == 1) {
                median = window[mid];
            } else {
                int other = mid - 1;  // an even window has two middles
                median = ((long) window[other] + window[mid]) / 2.0;
            }
            out[start] = median;
        }
        return out;
    }
}
