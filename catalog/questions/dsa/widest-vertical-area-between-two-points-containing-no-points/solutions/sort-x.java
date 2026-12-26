class Solution {
    public int maxWidthOfVerticalArea(int[][] points) {
        int n = points.length;
        int[] xs = new int[n]; // y never matters
        for (int i = 0; i < n; i++) {
            xs[i] = points[i][0];
        }
        Arrays.sort(xs);
        int best = 0;
        for (int i = 1; i < n; i++) {
            int left = xs[i - 1];
            int right = xs[i];
            int gap = right - left; // neighbours in order, so nothing is between them
            best = Math.max(best, gap);
        }
        return best;
    }
}
