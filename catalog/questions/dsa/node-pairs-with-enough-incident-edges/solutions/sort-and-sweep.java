class Solution {
    public int[] countPairs(int n, int[][] edges, int[] queries) {
        int[] degree = new int[n + 1];
        Map<Long, Integer> shared = new HashMap<>();
        for (int[] e : edges) {
            degree[e[0]]++;
            degree[e[1]]++;
            long key = (long) Math.min(e[0], e[1]) * (n + 1) + Math.max(e[0], e[1]);
            shared.merge(key, 1, Integer::sum);
        }
        int[] roadCounts = new int[n];
        for (int v = 1; v <= n; v++) {
            roadCounts[v - 1] = degree[v];
        }
        Arrays.sort(roadCounts);
        int[] sums = new int[shared.size()];
        int[] trueLoads = new int[shared.size()];
        int idx = 0;
        for (Map.Entry<Long, Integer> entry : shared.entrySet()) {
            int a = (int) (entry.getKey() / (n + 1));
            int b = (int) (entry.getKey() % (n + 1));
            int s = degree[a] + degree[b];
            sums[idx] = s;
            trueLoads[idx] = s - entry.getValue();
            idx++;
        }
        Arrays.sort(sums);
        Arrays.sort(trueLoads);
        int[] answers = new int[queries.length];
        for (int i = 0; i < queries.length; i++) {
            int q = queries[i];
            long count = 0;
            int lo = 0, hi = n - 1;
            while (lo < hi) {
                if (roadCounts[lo] + roadCounts[hi] > q) {
                    count += hi - lo;
                    hi--;
                } else {
                    lo++;
                }
            }
            count -= countGreater(sums, q) - countGreater(trueLoads, q);
            answers[i] = (int) count;
        }
        return answers;
    }

    private static int countGreater(int[] sorted, int q) {
        int lo = 0, hi = sorted.length;
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (sorted[mid] > q) {
                hi = mid;
            } else {
                lo = mid + 1;
            }
        }
        return sorted.length - lo;
    }
}
