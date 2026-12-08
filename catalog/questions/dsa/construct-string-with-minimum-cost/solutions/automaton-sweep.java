class Solution {
    public int minimumCost(String target, String[] words, int[] costs) {
        long inf = Long.MAX_VALUE / 4;
        int maxNodes = 1;
        for (String word : words) maxNodes += word.length();
        int[][] nxt = new int[maxNodes][26];
        for (int[] row : nxt) Arrays.fill(row, -1);
        long[] cost = new long[maxNodes];
        Arrays.fill(cost, inf);
        int[] depth = new int[maxNodes];
        int size = 1;
        for (int w = 0; w < words.length; w++) {
            int node = 0;
            for (char ch : words[w].toCharArray()) {
                int k = ch - 'a';
                if (nxt[node][k] < 0) {
                    nxt[node][k] = size;
                    depth[size] = depth[node] + 1;
                    size++;
                }
                node = nxt[node][k];
            }
            if (costs[w] < cost[node]) cost[node] = costs[w];
        }

        int[] fail = new int[size];
        int[] out = new int[size];
        int[] queue = new int[size];
        int head = 0, tail = 0;
        for (int k = 0; k < 26; k++) {
            if (nxt[0][k] < 0) nxt[0][k] = 0;
            else queue[tail++] = nxt[0][k];
        }
        while (head < tail) {
            int node = queue[head++];
            out[node] = cost[node] < inf ? node : out[fail[node]];
            for (int k = 0; k < 26; k++) {
                int v = nxt[node][k];
                if (v < 0) {
                    nxt[node][k] = nxt[fail[node]][k];
                } else {
                    fail[v] = nxt[fail[node]][k];
                    queue[tail++] = v;
                }
            }
        }

        int n = target.length();
        long[] best = new long[n + 1];
        Arrays.fill(best, inf);
        best[0] = 0;
        int state = 0;
        for (int i = 0; i < n; i++) {
            state = nxt[state][target.charAt(i) - 'a'];
            // Every word ending here is on this chain, and no two have the same length.
            for (int node = out[state]; node != 0; node = out[fail[node]]) {
                long cand = best[i + 1 - depth[node]] + cost[node];
                if (cand < best[i + 1]) best[i + 1] = cand;
            }
        }
        return best[n] >= inf ? -1 : (int) best[n];
    }
}
