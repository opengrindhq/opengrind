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
            int first = Arrays.binarySearch(coords, 0, m, intervals[day][0]);
            int last = Arrays.binarySearch(coords, 0, m, intervals[day][1]);
            int total = 0;
            int k = find(parent, first);
            while (k < last) {
                int gained = coords[k + 1] - coords[k];
                total += gained;
                int after = k + 1;
                parent[k] = after;
                k = find(parent, after);
            }
            result[day] = total;
        }
        return result;
    }

    private static int find(int[] parent, int cell) {
        while (parent[cell] != cell) {
            parent[cell] = parent[parent[cell]];
            cell = parent[cell];
        }
        return cell;
    }
}
