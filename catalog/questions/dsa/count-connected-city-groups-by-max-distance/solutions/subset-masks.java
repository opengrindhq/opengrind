class Solution {
    public int[] countConnectedGroups(int n, int[][] edges) {
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i <= n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }
        // dist[a][b] is the number of roads between cities a and b. Row 0 and column 0 are unused.
        int[][] dist = new int[n + 1][n + 1];
        for (int start = 1; start <= n; start++) {
            Arrays.fill(dist[start], -1);
            dist[start][start] = 0;
            ArrayDeque<Integer> queue = new ArrayDeque<>();
            queue.add(start);
            while (!queue.isEmpty()) {
                int x = queue.poll();
                for (int y : adj.get(x)) {
                    if (dist[start][y] < 0) {
                        dist[start][y] = dist[start][x] + 1;
                        queue.add(y);
                    }
                }
            }
        }
        int[] answer = new int[n - 1];
        for (int mask = 1; mask < (1 << n); mask++) {
            // Bit city - 1 of mask is set when the city is in the group.
            List<Integer> group = new ArrayList<>();
            for (int city = 1; city <= n; city++) {
                if (((mask >> (city - 1)) & 1) == 1) group.add(city);
            }
            int size = group.size();
            if (size < 2) continue;
            int inside = 0;
            for (int[] e : edges) {
                if (((mask >> (e[0] - 1)) & 1) == 1 && ((mask >> (e[1] - 1)) & 1) == 1) inside++;
            }
            // The roads form no loop, so each road inside the group joins two of its pieces.
            int pieces = size - inside;
            if (pieces != 1) continue;
            int spread = 0;
            for (int a : group) {
                for (int b : group) spread = Math.max(spread, dist[a][b]);
            }
            answer[spread - 1]++;
        }
        return answer;
    }
}
