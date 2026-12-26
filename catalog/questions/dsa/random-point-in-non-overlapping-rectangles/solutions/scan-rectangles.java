class Solution {
    private final int[][] rects;
    private final long total;
    private final Random rng = new Random();

    public Solution(int[][] rects) {
        this.rects = rects;
        long sum = 0;
        for (int[] rect : rects) {
            sum += (long) (rect[2] - rect[0] + 1) * (rect[3] - rect[1] + 1);
        }
        this.total = sum;
    }

    public int[] pick() {
        long r = Math.floorMod(rng.nextLong(), total);
        long offset = r;  // how far past the start of this rectangle's numbers r is
        for (int[] rect : rects) {
            long width = rect[2] - rect[0] + 1, height = rect[3] - rect[1] + 1;
            long size = width * height;
            if (offset < size) {
                int across = (int) (offset % width);
                int up = (int) (offset / width);
                return new int[] {rect[0] + across, rect[1] + up};
            }
            offset -= size;
        }
        return new int[0];  // never reached: r is below the total
    }
}
