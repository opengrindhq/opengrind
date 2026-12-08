class Solution {
    public int[] countConnectedGroups(int n, int[][] edges) {
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) {
            adj.get(e[0] - 1).add(e[1] - 1);
            adj.get(e[1] - 1).add(e[0] - 1);
        }
        // dist[a][b] is the number of roads between cities a and b.
        int[][] dist = new int[n][n];
        for (int s = 0; s < n; s++) {
            Arrays.fill(dist[s], -1);
            dist[s][s] = 0;
            ArrayDeque<Integer> queue = new ArrayDeque<>();
            queue.add(s);
            while (!queue.isEmpty()) {
                int x = queue.poll();
                for (int y : adj.get(x)) {
                    if (dist[s][y] < 0) {
                        dist[s][y] = dist[s][x] + 1;
                        queue.add(y);
                    }
                }
            }
        }
        int[] answer = new int[n - 1];
        for (int mask = 1; mask < (1 << n); mask++) {
            List<Integer> members = new ArrayList<>();
            for (int i = 0; i < n; i++) {
                if (((mask >> i) & 1) == 1) members.add(i);
            }
            int size = members.size();
            if (size < 2) continue;
            // A group of cities is connected in a tree exactly when it keeps size - 1 roads.
            int inside = 0;
            for (int[] e : edges) {
                if (((mask >> (e[0] - 1)) & 1) == 1 && ((mask >> (e[1] - 1)) & 1) == 1) inside++;
            }
            if (inside != size - 1) continue;
            int spread = 0;
            for (int a : members) {
                for (int b : members) spread = Math.max(spread, dist[a][b]);
            }
            answer[spread - 1]++;
        }
        return answer;
    }
}
