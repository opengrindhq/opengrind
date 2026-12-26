class Solution {
    private final List<int[]> points = new ArrayList<>();
    private final Random rng = new Random();

    public Solution(int[][] rects) {
        // Every covered point goes into one list, so a uniform choice from the list is a uniform point.
        for (int[] rect : rects) {
            for (int u = rect[0]; u <= rect[2]; u++) {
                for (int v = rect[1]; v <= rect[3]; v++) {
                    points.add(new int[] {u, v});
                }
            }
        }
    }

    public int[] pick() {
        return points.get(rng.nextInt(points.size()));
    }
}
