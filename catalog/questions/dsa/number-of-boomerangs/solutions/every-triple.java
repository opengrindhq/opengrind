class Solution {
    private int squared(int[] p, int[] q) {
        int dx = p[0] - q[0], dy = p[1] - q[1];
        return dx * dx + dy * dy;
    }

    public int numberOfBoomerangs(int[][] points) {
        int count = 0;
        int n = points.length;
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < n; j++) {
                for (int k = 0; k < n; k++) {
                    if (i != j && i != k && j != k) {
                        int toJ = squared(points[i], points[j]);
                        int toK = squared(points[i], points[k]);
                        if (toJ == toK) count++;
                    }
                }
            }
        }
        return count;
    }
}
