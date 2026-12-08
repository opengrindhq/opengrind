class Solution {
    public int[] solveQuadratic(int a, int b, int c) {
        long d = (long) b * b - 4L * a * c;
        if (d < 0) return new int[]{-1, -1};
        double s = Math.sqrt((double) d);
        double r1 = (-b + s) / (2.0 * a);
        double r2 = (-b - s) / (2.0 * a);
        return new int[]{(int) Math.floor(Math.max(r1, r2)), (int) Math.floor(Math.min(r1, r2))};
    }
}
