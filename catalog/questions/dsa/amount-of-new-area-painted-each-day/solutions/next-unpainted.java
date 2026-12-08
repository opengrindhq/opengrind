class Solution {
    public int[] paintNewArea(int[][] intervals) {
        int n = intervals.length;
        int[] pts = new int[2 * n];
        for (int i = 0; i < n; i++) {
            pts[2 * i] = intervals[i][0];
            pts[2 * i + 1] = intervals[i][1];
        }
        Arrays.sort(pts);
        int[] coords = new int[pts.length];
        int m = 0;
        for (int i = 0; i < pts.length; i++) {
            if (i == 0 || pts[i] != pts[i - 1]) {
                coords[m++] = pts[i];
            }
        }
        int[] parent = new int[m];
        for (int i = 0; i < m; i++) parent[i] = i;
        int[] result = new int[n];
        for (int day = 0; day < n; day++) {
            int start = Arrays.binarySearch(coords, 0, m, intervals[day][0]);
            int end = Arrays.binarySearch(coords, 0, m, intervals[day][1]);
            int total = 0;
            int k = findRoot(parent, start);
            while (k < end) {
                total += coords[k + 1] - coords[k];
                parent[k] = k + 1;
                k = findRoot(parent, k + 1);
            }
            result[day] = total;
        }
        return result;
    }

    private static int findRoot(int[] parent, int k) {
        while (parent[k] != k) {
            parent[k] = parent[parent[k]];
            k = parent[k];
        }
        return k;
    }
}
