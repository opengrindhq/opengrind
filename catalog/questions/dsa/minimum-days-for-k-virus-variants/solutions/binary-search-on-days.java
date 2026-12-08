class Solution {
    public int minDays(int[][] points, int k) {
        int n = points.length;
        int[] us = new int[n];
        int[] vs = new int[n];
        for (int i = 0; i < n; i++) {
            us[i] = points[i][0] + points[i][1];
            vs[i] = points[i][0] - points[i][1];
        }
        int lo = 0, hi = 80000;
        while (lo < hi) {
            int mid = (lo + hi) / 2;
            if (reachable(points, us, vs, k, mid)) hi = mid;
            else lo = mid + 1;
        }
        return lo;
    }

    private boolean reachable(int[][] points, int[] us, int[] vs, int k, int days) {
        int[] offU = {0, 1, 0};
        int[] offV = {0, 0, 1};
        for (int pu : us) {
            for (int qv : vs) {
                for (int t = 0; t < 3; t++) {
                    int cu = pu - days + offU[t];
                    int cv = qv - days + offV[t];
                    if ((cu - cv) % 2 != 0) continue;
                    int x = (cu + cv) / 2, y = (cu - cv) / 2;
                    int count = 0;
                    for (int[] p : points) {
                        if (Math.abs(x - p[0]) + Math.abs(y - p[1]) <= days) count++;
                    }
                    if (count >= k) return true;
                }
            }
        }
        return false;
    }
}
