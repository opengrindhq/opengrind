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
        // first[c]: letters city c gets wrong in the first block.
        int[] first = new int[n];
        for (int c = 0; c < n; c++) first[c] = cost(codes[c], target, 0);
        int[] best = first;
        for (int t = 1; t < k; t++) {
            int[] nxt = new int[n];
            Arrays.fill(nxt, INF);
            for (int c = 0; c < n; c++) {
                // The smallest count among the cities the walk can come from.
                int reach = INF;
                for (int p : adj.get(c)) reach = Math.min(reach, best[p]);
                if (reach < INF) {
                    int wrong = cost(codes[c], target, 3 * t);
                    nxt[c] = reach + wrong;
                }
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
