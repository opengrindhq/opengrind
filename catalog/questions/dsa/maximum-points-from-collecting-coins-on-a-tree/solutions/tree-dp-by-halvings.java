class Solution {
    public int maximumPoints(int[][] edges, int[] coins, int k) {
        int n = coins.length;
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }
        int[] parent = new int[n];
        Arrays.fill(parent, -1);
        boolean[] seen = new boolean[n];
        int[] order = new int[n];
        int count = 0;
        Deque<Integer> stack = new ArrayDeque<>();
        seen[0] = true;
        stack.push(0);
        while (!stack.isEmpty()) {
            int v = stack.pop();
            order[count++] = v;
            for (int w : adj.get(v)) {
                if (!seen[w]) {
                    seen[w] = true;
                    parent[w] = v;
                    stack.push(w);
                }
            }
        }

        // Coins are at most 10^4 < 2^14, so after 14 halvings a node holds nothing and the cap is exact.
        final int LEVELS = 15;
        long[][] total = new long[n][LEVELS];
        long answer = 0;
        for (int i = n - 1; i >= 0; i--) {
            int v = order[i];
            long[] below = total[v];
            // Each array has one entry for every number of halvings d above v.
            long[] left = new long[LEVELS];
            long[] first = new long[LEVELS];
            long[] second = new long[LEVELS];
            long[] best = new long[LEVELS];
            for (int d = 0; d < LEVELS; d++) {
                left[d] = coins[v] >> d;
                first[d] = left[d] - k + below[d];
                second[d] = (left[d] >> 1) + below[Math.min(d + 1, LEVELS - 1)];
                best[d] = Math.max(first[d], second[d]);
            }
            if (v == 0) answer = best[0];
            if (parent[v] >= 0) {
                long[] up = total[parent[v]];
                for (int d = 0; d < LEVELS; d++) up[d] += best[d];
            }
        }
        return (int) answer;
    }
}
