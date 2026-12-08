class Solution {
    public int maxBuilding(int n, int[][] restrictions) {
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
        for (int k = 1; k < m; k++) caps[k] = Math.min(caps[k], caps[k - 1] + ids[k] - ids[k - 1]);
        for (int k = m - 2; k >= 0; k--) caps[k] = Math.min(caps[k], caps[k + 1] + ids[k + 1] - ids[k]);
        long best = caps[m - 1] + (n - ids[m - 1]);
        for (int k = 0; k + 1 < m; k++) {
            best = Math.max(best, (caps[k] + caps[k + 1] + ids[k + 1] - ids[k]) / 2);
        }
        return (int) best;
    }
}
