class Solution {
    public int numberOfPairs(int[][] points) {
        int[][] pts = points.clone();
        Arrays.sort(pts, (p, q) -> p[0] != q[0] ? Integer.compare(p[0], q[0]) : Integer.compare(q[1], p[1]));
        int n = pts.length;
        int count = 0;
        for (int i = 0; i < n; i++) {
            long top = Long.MIN_VALUE;
            int ay = pts[i][1];
            for (int j = i + 1; j < n; j++) {
                int by = pts[j][1];
                if (by > ay) continue;
                if (by > top) {
                    count++;
                    top = by;
                }
            }
        }
        return count;
    }
}
