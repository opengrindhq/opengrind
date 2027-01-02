class Solution {
    public long maximumStrength(int[] nums, int k) {
        final long NEG = Long.MIN_VALUE / 4;
        // finished[j]: the best total of j subarrays that have all ended.
        // stillOpen[j]: the best total when subarray j includes the current element.
        long[] finished = new long[k + 1];
        long[] stillOpen = new long[k + 1];
        Arrays.fill(finished, NEG);
        Arrays.fill(stillOpen, NEG);
        finished[0] = 0;
        for (int x : nums) {
            // From k down to 1, so finished[j - 1] has not seen x yet.
            for (int j = k; j >= 1; j--) {
                long weight = (j % 2 == 1) ? (k - j + 1) : -(k - j + 1);
                long push = weight * x;
                long extend = stillOpen[j];
                long begin = finished[j - 1];
                long start = Math.max(extend, begin);
                if (start > NEG) stillOpen[j] = start + push;
                long leaveOut = finished[j];
                finished[j] = Math.max(leaveOut, stillOpen[j]);
            }
        }
        return finished[k];
    }
}
