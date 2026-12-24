class Solution {
    public boolean validSquare(int[] p1, int[] p2, int[] p3, int[] p4) {
        int[][] points = {p1, p2, p3, p4};
        long[] dists = new long[6];
        int count = 0;
        for (int i = 0; i < 4; i++) {
            for (int j = i + 1; j < 4; j++) {
                int[] p = points[i], q = points[j];
                long dx = p[0] - q[0];
                long dy = p[1] - q[1];
                long squared = dx * dx + dy * dy;  // squared, so no square roots are needed
                dists[count++] = squared;
            }
        }
        Arrays.sort(dists);
        long side = dists[0];
        boolean sidesMatch = side > 0 && side == dists[1] && side == dists[2] && side == dists[3];
        boolean firstDiagonalFits = dists[4] == 2 * side;
        boolean secondDiagonalFits = dists[5] == 2 * side;
        return sidesMatch && firstDiagonalFits && secondDiagonalFits;
    }
}
