class Solution {
    public boolean hasReflectionLine(int[][] points) {
        HashSet<String> seen = new HashSet<>();
        int lo = Integer.MAX_VALUE, hi = Integer.MIN_VALUE;
        for (int[] p : points) {
            seen.add(p[0] + "," + p[1]);
            lo = Math.min(lo, p[0]);
            hi = Math.max(hi, p[0]);
        }
        // The line sits at (lo + hi) / 2, so a point at x mirrors to lo + hi - x.
        int total = lo + hi;
        for (int[] p : points) {
            if (!seen.contains((total - p[0]) + "," + p[1])) return false;
        }
        return true;
    }
}
