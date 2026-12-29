class Solution {
    private static final long INF = Long.MAX_VALUE / 4;

    public long minimumCost(String source, String target, String[] original, String[] changed, int[] cost) {
        // Number every rule text, and find the cheapest chain of rules between each pair of texts.
        Map<String, Integer> ids = new HashMap<>();
        for (String text : original) ids.putIfAbsent(text, ids.size());
        for (String text : changed) ids.putIfAbsent(text, ids.size());
        long[][] dist = cheapestChains(ids, original, changed, cost);

        // A prefix tree over the rule texts. finish[node] is the text that ends there, or -1.
        int most = 1;
        for (String text : ids.keySet()) most += text.length();
        int[][] child = new int[most][26];
        int[] finish = new int[most];
        buildTree(ids, child, finish);

        // best[p] is the least cost to put the first p letters right.
        int n = source.length();
        long[] best = new long[n + 1];
        Arrays.fill(best, INF);
        best[0] = 0;
        for (int start = 0; start < n; start++) {
            if (best[start] >= INF) continue;
            if (source.charAt(start) == target.charAt(start)) best[start + 1] = Math.min(best[start + 1], best[start]);
            // Walk both strings down the tree together, one letter a pass.
            int x = 0, y = 0;
            for (int stop = start + 1; stop <= n; stop++) {
                x = child[x][source.charAt(stop - 1) - 'a'];
                y = child[y][target.charAt(stop - 1) - 'a'];
                if (x < 0 || y < 0) break;
                if (finish[x] >= 0 && finish[y] >= 0) {
                    long chain = dist[finish[x]][finish[y]];
                    if (chain < INF) best[stop] = Math.min(best[stop], best[start] + chain);
                }
            }
        }
        return best[n] >= INF ? -1 : best[n];
    }

    private static long[][] cheapestChains(Map<String, Integer> ids, String[] original, String[] changed, int[] cost) {
        int m = ids.size();
        long[][] dist = new long[m][m];
        for (long[] row : dist) Arrays.fill(row, INF);
        for (int a = 0; a < m; a++) dist[a][a] = 0;
        for (int r = 0; r < original.length; r++) {
            int a = ids.get(original[r]), b = ids.get(changed[r]);
            dist[a][b] = Math.min(dist[a][b], cost[r]);
        }
        for (int k = 0; k < m; k++)
            for (int i = 0; i < m; i++)
                if (dist[i][k] < INF)
                    for (int j = 0; j < m; j++)
                        dist[i][j] = Math.min(dist[i][j], dist[i][k] + dist[k][j]);
        return dist;
    }

    private static void buildTree(Map<String, Integer> ids, int[][] child, int[] finish) {
        for (int[] row : child) Arrays.fill(row, -1);
        Arrays.fill(finish, -1);
        int size = 1;
        for (Map.Entry<String, Integer> entry : ids.entrySet()) {
            int node = 0;
            for (char letter : entry.getKey().toCharArray()) {
                int c = letter - 'a';
                if (child[node][c] < 0) child[node][c] = size++;
                node = child[node][c];
            }
            finish[node] = entry.getValue();
        }
    }
}
