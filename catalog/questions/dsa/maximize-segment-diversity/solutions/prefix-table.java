class Solution {
    public int maxDiversity(int[] values, int k) {
        int n = values.length;
        // distinct[start][i] is the number of different values in values[start..i-1].
        int[][] distinct = new int[n + 1][n + 1];
        for (int start = 0; start < n; start++) {
            Set<Integer> seen = new HashSet<>();
            for (int i = start + 1; i <= n; i++) {
                int value = values[i - 1];
                seen.add(value);
                int score = seen.size();
                distinct[start][i] = score;
            }
        }
        // best[i] is the best total for the first i values, or -1 if they can't be split into the parts so far.
        int[] best = new int[n + 1];
        Arrays.fill(best, -1);
        best[0] = 0;
        for (int part = 1; part <= k; part++) {
            int[] fewer = best; // the same totals with one part fewer
            best = new int[n + 1];
            Arrays.fill(best, -1);
            for (int i = 1; i <= n; i++) {
                // The newest part is values[start..i-1].
                for (int start = 0; start < i; start++) {
                    if (fewer[start] >= 0) {
                        int total = fewer[start] + distinct[start][i];
                        best[i] = Math.max(best[i], total);
                    }
                }
            }
        }
        return best[n];
    }
}
