class Solution {
    public long numberOfPairs(int[] nums1, int[] nums2, int k) {
        int top = 0;
        for (int v : nums1) top = Math.max(top, v);
        int[] count = new int[top + 1];
        for (int v : nums1) count[v]++;
        long[] answerFor = new long[top + 1];
        boolean[] done = new boolean[top + 1];
        long total = 0;
        for (int y : nums2) {
            long t = (long) y * k;
            if (t > top) continue;
            int d = (int) t;
            if (!done[d]) {
                // Add the slots d, 2d, 3d and so on: the only values d divides.
                long sum = 0;
                for (int m = d; m <= top; m += d) sum += count[m];
                answerFor[d] = sum;
                done[d] = true;
            }
            long pairs = answerFor[d];
            total += pairs;
        }
        return total;
    }
}
