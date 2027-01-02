class Solution {
    public double[] lineIntersection(int[] a, int[] b, int[] p, int[] q) {
        long abx = b[0] - a[0], aby = b[1] - a[1];
        long pqx = q[0] - p[0], pqy = q[1] - p[1];
        long apx = p[0] - a[0], apy = p[1] - a[1];
        // How far off PQ the walk starts, and how much of that one step of AB closes.
        long off = cross(apx, apy, pqx, pqy);
        long closes = cross(abx, aby, pqx, pqy);
        if (closes == 0) return new double[]{-1.0, -1.0};
        double steps = (double) off / closes;
        double x = a[0] + steps * abx, y = a[1] + steps * aby;
        return new double[]{x, y};
    }

    /** Twice the area of the triangle between two arrows, with a sign for the side. */
    private long cross(long ux, long uy, long vx, long vy) {
        return ux * vy - uy * vx;
    }
}
