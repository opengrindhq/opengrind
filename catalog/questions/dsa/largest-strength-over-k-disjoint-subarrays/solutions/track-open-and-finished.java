class Solution {
    public long maximumStrength(int[] nums, int k) {
        final long NEG = Long.MIN_VALUE / 4;
        long[] finished = new long[k + 1];
        long[] openNow = new long[k + 1];
        Arrays.fill(finished, NEG);
        Arrays.fill(openNow, NEG);
        finished[0] = 0;
        for (int x : nums) {
            for (int j = k; j >= 1; j--) {
                long weight = (j % 2 == 1) ? (k - j + 1) : -(k - j + 1);
                long start = Math.max(openNow[j], finished[j - 1]);
                if (start > NEG) openNow[j] = start + weight * x;
                finished[j] = Math.max(finished[j], openNow[j]);
            }
        }
        return finished[k];
    }
}
