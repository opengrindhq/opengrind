class Solution {
    public int colorTheGrid(int m, int n) {
        final long MOD = 1000000007L;
        // A column is legal when no two cells in it match.
        List<int[]> columns = new ArrayList<>();
        int total = 1;
        for (int i = 0; i < m; i++) total *= 3;
        for (int code = 0; code < total; code++) {
            int[] col = new int[m];
            int c = code;
            for (int i = 0; i < m; i++) {
                col[i] = c % 3;
                c /= 3;
            }
            boolean ok = true;
            for (int i = 0; i + 1 < m; i++) {
                if (col[i] == col[i + 1]) ok = false;
            }
            if (ok) columns.add(col);
        }
        int v = columns.size();
        // Two columns can sit side by side when every row differs between them.
        List<List<Integer>> neighbours = new ArrayList<>();
        for (int b = 0; b < v; b++) {
            List<Integer> list = new ArrayList<>();
            for (int a = 0; a < v; a++) {
                boolean ok = true;
                for (int i = 0; i < m; i++) {
                    if (columns.get(a)[i] == columns.get(b)[i]) ok = false;
                }
                if (ok) list.add(a);
            }
            neighbours.add(list);
        }
        long[] dp = new long[v];
        Arrays.fill(dp, 1);
        for (int step = 1; step < n; step++) {
            long[] next = new long[v];
            for (int b = 0; b < v; b++) {
                long sum = 0;
                for (int a : neighbours.get(b)) sum += dp[a];
                next[b] = sum % MOD;
            }
            dp = next;
        }
        long answer = 0;
        for (long x : dp) answer = (answer + x) % MOD;
        return (int) answer;
    }
}
