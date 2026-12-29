class Solution {
    public int maxBuilding(int n, int[][] restrictions) {
        // Building 1 is fixed at height 0, so it joins the limits as well.
        int m = restrictions.length + 1;
        int[][] limits = new int[m][];
        limits[0] = new int[]{1, 0};
        for (int i = 0; i < restrictions.length; i++) limits[i + 1] = restrictions[i];
        Arrays.sort(limits, (a, b) -> Integer.compare(a[0], b[0]));
        long[] ids = new long[m];
        long[] caps = new long[m];
        for (int k = 0; k < m; k++) {
            ids[k] = limits[k][0];
            caps[k] = limits[k][1];
        }
        // A cap may be no more than its left neighbor's cap plus the distance between them, and the same from the right.
        for (int i = 1; i < m; i++) {
            long climb = ids[i] - ids[i - 1];
            long fromLeft = caps[i - 1] + climb;
            caps[i] = Math.min(caps[i], fromLeft);
        }
        for (int j = m - 2; j >= 0; j--) {
            long back = ids[j + 1] - ids[j];
            long fromRight = caps[j + 1] + back;
            caps[j] = Math.min(caps[j], fromRight);
        }
        // After the last cap the row can climb to the end. Between two caps it peaks where their slopes meet.
        long best = caps[m - 1] + (n - ids[m - 1]);
        for (int k = 0; k + 1 < m; k++) {
            long leftCap = caps[k], rightCap = caps[k + 1];
            long gap = ids[k + 1] - ids[k];
            long peak = (leftCap + rightCap + gap) / 2;
            best = Math.max(best, peak);
        }
        return (int) best;
    }
}
