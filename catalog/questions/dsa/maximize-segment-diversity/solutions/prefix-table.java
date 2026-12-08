class Solution {
    public int maxDiversity(int[] values, int k) {
        int n = values.length;
        int[][] distinct = new int[n + 1][n + 1];
        for (int j = 0; j < n; j++) {
            Set<Integer> seen = new HashSet<>();
            for (int i = j; i < n; i++) {
                seen.add(values[i]);
                distinct[j][i + 1] = seen.size();
            }
        }
        int[] best = new int[n + 1];
        Arrays.fill(best, -1);
        best[0] = 0;
        for (int step = 0; step < k; step++) {
            int[] nxt = new int[n + 1];
            Arrays.fill(nxt, -1);
            for (int i = 1; i <= n; i++) {
                for (int j = 0; j < i; j++) {
                    if (best[j] >= 0) {
                        nxt[i] = Math.max(nxt[i], best[j] + distinct[j][i]);
                    }
                }
            }
            best = nxt;
        }
        return best[n];
    }
}
