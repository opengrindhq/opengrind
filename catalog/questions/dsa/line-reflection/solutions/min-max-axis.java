class Solution {
    public boolean hasReflectionLine(int[][] points) {
        HashSet<String> seen = new HashSet<>();
        int lo = points[0][0], hi = points[0][0];
        for (int[] p : points) {
            seen.add(p[0] + "," + p[1]);
            lo = Math.min(lo, p[0]);
            hi = Math.max(hi, p[0]);
        }
        int total = lo + hi; // a point's x and its mirror's x add up to this; the line stands at total / 2
        for (int[] p : points) {
            int mirror = total - p[0];
            if (!seen.contains(mirror + "," + p[1])) return false;
        }
        return true;
    }
}
