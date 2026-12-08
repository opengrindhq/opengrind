class Solution {
    public int[] closestRoom(int[][] rooms, int[][] queries) {
        int n = rooms.length;
        int[][] byId = rooms.clone();
        Arrays.sort(byId, (x, y) -> Integer.compare(x[0], y[0]));
        int[] ids = new int[n];
        for (int i = 0; i < n; i++) ids[i] = byId[i][0];
        Integer[] bySize = new Integer[n];
        for (int i = 0; i < n; i++) bySize[i] = i;
        Arrays.sort(bySize, (x, y) -> Integer.compare(byId[x][1], byId[y][1]));
        // right[p] leads to the first room at or after position p that is still present;
        // left[p + 1] leads to the last room at or before position p that is still present.
        int[] right = new int[n + 1];
        int[] left = new int[n + 1];
        for (int i = 0; i <= n; i++) {
            right[i] = i;
            left[i] = i;
        }
        int q = queries.length;
        Integer[] qorder = new Integer[q];
        for (int i = 0; i < q; i++) qorder[i] = i;
        Arrays.sort(qorder, (x, y) -> Integer.compare(queries[x][1], queries[y][1]));
        int[] answers = new int[q];
        Arrays.fill(answers, -1);
        int removed = 0;
        for (int qi : qorder) {
            int preferred = queries[qi][0], need = queries[qi][1];
            while (removed < n && byId[bySize[removed]][1] < need) {
                int p = bySize[removed];
                right[p] = p + 1;
                left[p + 1] = p;
                removed++;
            }
            int pos = lowerBound(ids, preferred);
            int r = findRoot(right, pos);
            int bestId = -1, bestDist = -1;
            if (r < n) {
                bestId = ids[r];
                bestDist = ids[r] - preferred;
            }
            int k = findRoot(left, pos);
            if (k > 0) {
                int dl = preferred - ids[k - 1];
                if (bestId == -1 || dl <= bestDist) {
                    bestId = ids[k - 1];
                    bestDist = dl;
                }
            }
            answers[qi] = bestId;
        }
        return answers;
    }

    private static int findRoot(int[] parent, int x) {
        while (parent[x] != x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    }

    private static int lowerBound(int[] sorted, int key) {
        int lo = 0, hi = sorted.length;
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (sorted[mid] < key) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }
}
