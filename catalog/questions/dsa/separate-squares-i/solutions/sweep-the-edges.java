class Solution {
    public double separateSquares(int[][] squares) {
        TreeMap<Long, Long> widthChange = new TreeMap<>();
        long total = 0;
        for (int[] s : squares) {
            long y = s[1], side = s[2];
            total += side * side;
            widthChange.merge(y, side, Long::sum);
            widthChange.merge(y + side, -side, Long::sum);
        }
        List<Long> heights = new ArrayList<>(widthChange.keySet());
        long width = 0, below = 0;
        for (int i = 0; i + 1 < heights.size(); i++) {
            long y = heights.get(i);
            width += widthChange.get(y);
            long gain = width * (heights.get(i + 1) - y);
            if (2 * (below + gain) >= total)
                return y + (double) (total - 2 * below) / (2.0 * width);
            below += gain;
        }
        return heights.get(heights.size() - 1);
    }
}
