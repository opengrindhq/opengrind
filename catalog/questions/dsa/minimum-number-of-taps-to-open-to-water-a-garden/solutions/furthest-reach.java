class Solution {
    public int minTaps(int n, int[] ranges) {
        // best[s] is the furthest end, clamped to the garden, of any tap whose stretch starts at s.
        int[] best = new int[n + 1];
        for (int j = 0; j <= n; j++) {
            int start = Math.max(0, j - ranges[j]);
            int end = Math.min(n, j + ranges[j]);
            best[start] = Math.max(best[start], end);
        }
        int taps = 0, covered = 0, far = 0, i = 0;
        while (covered < n) {
            while (i <= covered) {
                far = Math.max(far, best[i]);
                i++;
            }
            if (far <= covered) return -1;
            taps++;
            covered = far;
        }
        return taps;
    }
}
