class Solution {
    public double separateSquares(int[][] squares) {
        // The width the line cuts through changes only at the bottom and top edges of the squares.
        long total = 0;
        TreeMap<Long, Long> widthChange = new TreeMap<>();
        for (int[] s : squares) {
            long bottom = s[1], side = s[2];
            long top = bottom + side;
            total += side * side;
            widthChange.merge(bottom, side, Long::sum);
            widthChange.merge(top, -side, Long::sum);
        }
        List<Long> heights = new ArrayList<>(widthChange.keySet());
        double half = total / 2.0;
        long width = 0, below = 0;
        for (int i = 0; i + 1 < heights.size(); i++) {
            long low = heights.get(i), high = heights.get(i + 1);
            long change = widthChange.get(low);
            width += change;
            long tall = high - low;
            long gain = width * tall;
            if (below + gain >= half) {
                // Half is reached inside this stretch, where the area grows by `width` for each unit up.
                double missing = half - below;
                double climb = missing / width;
                double line = low + climb;
                return line;
            }
            below += gain;
        }
        return heights.get(heights.size() - 1);
    }
}
