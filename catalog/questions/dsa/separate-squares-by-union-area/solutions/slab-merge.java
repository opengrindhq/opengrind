class Solution {
    public double separateSquares(int[][] squares) {
        // Cut the plane at every bottom and top edge. No square starts or ends inside a band between two cuts.
        TreeSet<Long> edges = new TreeSet<>();
        for (int[] s : squares) {
            edges.add((long) s[1]);
            edges.add((long) s[1] + s[2]);
        }
        List<Long> heights = new ArrayList<>(edges);
        List<long[]> bands = new ArrayList<>(); // {bottom, top, covered width}
        long total = 0;
        for (int i = 0; i + 1 < heights.size(); i++) {
            long bottom = heights.get(i), top = heights.get(i + 1);
            List<long[]> spans = new ArrayList<>();
            for (int[] s : squares) {
                if (s[1] <= bottom && top <= (long) s[1] + s[2]) {
                    spans.add(new long[]{s[0], (long) s[0] + s[2]});
                }
            }
            spans.sort((p, q) -> Long.compare(p[0], q[0]));
            // Join the spans that overlap or touch into blocks, and add up the blocks' widths.
            long width = 0;
            long start = -1, end = -1; // -1: no block yet
            for (long[] span : spans) {
                long left = span[0], right = span[1];
                if (end == -1 || left > end) {
                    if (end != -1) width += end - start;
                    start = left;
                    end = right;
                } else {
                    end = Math.max(end, right);
                }
            }
            if (end != -1) width += end - start;
            long tall = top - bottom;
            long area = width * tall;
            total += area;
            bands.add(new long[]{bottom, top, width});
        }
        // Climb the bands until half of the covered area is below, then solve inside that band.
        double half = total / 2.0;
        long below = 0;
        for (long[] band : bands) {
            long low = band[0], high = band[1], covered = band[2];
            long gain = covered * (high - low);
            if (below + gain >= half) {
                double missing = half - below;
                double height = low + missing / covered;
                return height;
            }
            below += gain;
        }
        return (double) heights.get(heights.size() - 1);
    }
}
