class Solution {
    public String[] circleIntersections(int[][] cases) {
        String[] out = new String[cases.length];
        for (int i = 0; i < cases.length; i++) {
            int[] c = cases[i];
            long dx = (long) c[0] - c[2];
            long dy = (long) c[1] - c[3];
            long d2 = dx * dx + dy * dy;
            long sum = (long) c[4] + c[5];
            long diff = (long) c[4] - c[5];
            out[i] = (diff * diff <= d2 && d2 <= sum * sum) ? "YES" : "NO";
        }
        return out;
    }
}
