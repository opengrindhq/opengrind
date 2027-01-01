class Solution {
    public int countSquares(int[] xs, int[] ys) {
        int n = xs.length;
        Set<Long> points = new HashSet<>();
        for (int i = 0; i < n; i++) points.add(key(xs[i], ys[i]));
        int count = 0;
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < n; j++) {
                if (i == j) continue;
                int dx = xs[j] - xs[i], dy = ys[j] - ys[i];
                // A quarter turn to the left makes the step (dx, dy) into (-dy, dx).
                int ax = xs[i] - dy, ay = ys[i] + dx;
                int bx = xs[j] - dy, by = ys[j] + dx;
                boolean found = points.contains(key(ax, ay)) && points.contains(key(bx, by));
                if (found) count++;
            }
        }
        // Each square is found once for each of its four sides, walked in one direction.
        return count / 4;
    }

    // One number for each place. A turned corner stays within 3000 of zero on both axes.
    private long key(int x, int y) {
        return (x + 5000L) * 10000 + (y + 5000);
    }
}
