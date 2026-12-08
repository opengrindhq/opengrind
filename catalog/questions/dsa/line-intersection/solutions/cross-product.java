class Solution {
    public double[] lineIntersection(int[] a, int[] b, int[] p, int[] q) {
        long d1x = b[0] - a[0], d1y = b[1] - a[1];
        long d2x = q[0] - p[0], d2y = q[1] - p[1];
        long denom = d1x * d2y - d1y * d2x;
        if (denom == 0) return new double[]{-1.0, -1.0};
        double t = (double) ((p[0] - a[0]) * d2y - (p[1] - a[1]) * d2x) / denom;
        return new double[]{a[0] + t * d1x, a[1] + t * d1y};
    }
}
