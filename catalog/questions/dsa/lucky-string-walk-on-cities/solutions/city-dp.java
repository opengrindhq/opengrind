class Solution {
    public int minMismatches(String[] codes, int[][] roads, String target) {
        int n = codes.length;
        int k = target.length() / 3;
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int[] r : roads) {
            adj.get(r[0]).add(r[1]);
            adj.get(r[1]).add(r[0]);
        }
        final int INF = 1000000000;
        int[] best = new int[n];
        for (int c = 0; c < n; c++) best[c] = cost(codes[c], target, 0);
        for (int t = 1; t < k; t++) {
            int[] nxt = new int[n];
            for (int c = 0; c < n; c++) {
                int reach = INF;
                for (int p : adj.get(c)) reach = Math.min(reach, best[p]);
                nxt[c] = reach < INF ? reach + cost(codes[c], target, 3 * t) : INF;
            }
            best = nxt;
        }
        int ans = INF;
        for (int v : best) ans = Math.min(ans, v);
        return ans;
    }

    private static int cost(String code, String target, int start) {
        int c = 0;
        for (int i = 0; i < 3; i++) if (code.charAt(i) != target.charAt(start + i)) c++;
        return c;
    }
}
