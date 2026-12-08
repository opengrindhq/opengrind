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

        final int LEVELS = 15;
        long[][] total = new long[n][LEVELS];
        long answer = 0;
        for (int i = n - 1; i >= 0; i--) {
            int v = order[i];
            long[] row = new long[LEVELS];
            for (int d = 0; d < LEVELS; d++) {
                long cur = coins[v] >> d;
                long keep = cur - k + total[v][d];
                long halve = (cur >> 1) + total[v][Math.min(d + 1, LEVELS - 1)];
                row[d] = Math.max(keep, halve);
            }
            if (v == 0) answer = row[0];
            if (parent[v] >= 0) {
                for (int d = 0; d < LEVELS; d++) total[parent[v]][d] += row[d];
            }
        }
        return (int) answer;
    }
}
