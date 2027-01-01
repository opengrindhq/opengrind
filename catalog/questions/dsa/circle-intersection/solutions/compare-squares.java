class Solution {
    public String[] circleIntersections(int[][] cases) {
        String[] out = new String[cases.length];
        for (int i = 0; i < cases.length; i++) {
            int[] c = cases[i];
            long dx = (long) c[2] - c[0];
            long dy = (long) c[3] - c[1];
            long d2 = dx * dx + dy * dy;
            long nearest = (long) c[4] - c[5];
            long farthest = (long) c[4] + c[5];
            long nearest2 = nearest * nearest;
            long farthest2 = farthest * farthest;
            String answer = nearest2 <= d2 && d2 <= farthest2 ? "YES" : "NO";
            out[i] = answer;
        }
        return out;
    }
}
