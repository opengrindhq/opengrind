class Solution {
    public long minimumCost(String source, String target, String[] original, String[] changed, int[] cost) {
        final long INF = Long.MAX_VALUE / 4;
        // Number every distinct rule text.
        Map<String, Integer> ids = new HashMap<>();
        for (String text : original) if (!ids.containsKey(text)) ids.put(text, ids.size());
        for (String text : changed) if (!ids.containsKey(text)) ids.put(text, ids.size());
        int m = ids.size();

        // Cheapest chain of rules between every pair of texts.
        long[][] dist = new long[m][m];
        for (long[] row : dist) Arrays.fill(row, INF);
        for (int i = 0; i < m; i++) dist[i][i] = 0;
        for (int r = 0; r < original.length; r++) {
            int u = ids.get(original[r]), v = ids.get(changed[r]);
            dist[u][v] = Math.min(dist[u][v], cost[r]);
        }
        for (int k = 0; k < m; k++)
            for (int i = 0; i < m; i++)
                for (int j = 0; j < m; j++)
                    if (dist[i][k] < INF && dist[k][j] < INF && dist[i][k] + dist[k][j] < dist[i][j])
                        dist[i][j] = dist[i][k] + dist[k][j];

        // Prefix tree over the rule texts.
        int total = 1;
        for (String text : ids.keySet()) total += text.length();
        int[][] child = new int[total][26];
        for (int[] row : child) Arrays.fill(row, -1);
        int[] finish = new int[total];
        Arrays.fill(finish, -1);
        int nodes = 1;
        for (Map.Entry<String, Integer> entry : ids.entrySet()) {
            int node = 0;
            String text = entry.getKey();
            for (int k = 0; k < text.length(); k++) {
                int c = text.charAt(k) - 'a';
                if (child[node][c] < 0) child[node][c] = nodes++;
                node = child[node][c];
            }
            finish[node] = entry.getValue();
        }

        int n = source.length();
        long[] best = new long[n + 1];
        Arrays.fill(best, INF);
        best[0] = 0;
        for (int start = 0; start < n; start++) {
            if (best[start] >= INF) continue;
            if (source.charAt(start) == target.charAt(start)) best[start + 1] = Math.min(best[start + 1], best[start]);
            int[] fromSource = textsAt(source, start, child, finish);
            int[] fromTarget = textsAt(target, start, child, finish);
            for (int length = 1; start + length <= n; length++) {
                int a = fromSource[length], b = fromTarget[length];
                if (a >= 0 && b >= 0 && dist[a][b] < INF)
                    best[start + length] = Math.min(best[start + length], best[start] + dist[a][b]);
            }
        }
        return best[n] >= INF ? -1 : best[n];
    }

    private static int[] textsAt(String s, int start, int[][] child, int[] finish) {
        int[] found = new int[s.length() - start + 1];
        Arrays.fill(found, -1);
        int node = 0;
        for (int k = start; k < s.length(); k++) {
            node = child[node][s.charAt(k) - 'a'];
            if (node < 0) break;
            if (finish[node] >= 0) found[k - start + 1] = finish[node];
        }
        return found;
    }
}
