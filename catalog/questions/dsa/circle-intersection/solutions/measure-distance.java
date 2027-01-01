class Solution {
    public String[] circleIntersections(int[][] cases) {
        String[] out = new String[cases.length];
        for (int i = 0; i < cases.length; i++) {
            int[] c = cases[i];
            long dx = Math.abs((long) c[0] - c[2]);
            long dy = Math.abs((long) c[1] - c[3]);
            long d2 = dx * dx + dy * dy;
            long down = wholeRoot(d2, dx + dy);
            long up = down * down == d2 ? down : down + 1;
            long nearest = Math.abs((long) c[4] - c[5]);
            long farthest = (long) c[4] + c[5];
            String answer = nearest <= down && up <= farthest ? "YES" : "NO";
            out[i] = answer;
        }
        return out;
    }

    // The largest whole number whose square is at most `square`. It is never above `high`.
    private long wholeRoot(long square, long high) {
        long low = 0;
        while (low < high) {
            long mid = (low + high + 1) / 2;
            if (mid <= square / mid) low = mid;
            else high = mid - 1;
        }
        return low;
    }
}
