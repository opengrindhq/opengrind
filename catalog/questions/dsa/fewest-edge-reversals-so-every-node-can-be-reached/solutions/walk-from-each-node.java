class Solution {
    public int[] minEdgeReversals(int n, int[][] edges) {
        // Each road is stored at both ends: +1 when walking along it, -1 when walking against it.
        List<List<int[]>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) {
            adj.get(e[0]).add(new int[]{e[1], 1});
            adj.get(e[1]).add(new int[]{e[0], -1});
        }
        int[] answer = new int[n];
        for (int start = 0; start < n; start++) {
            // Walk out from this start, whatever the arrows say, and list the roads that point back at us.
            List<int[]> toTurn = new ArrayList<>();
            boolean[] visited = new boolean[n];
            visited[start] = true;
            Deque<Integer> pending = new ArrayDeque<>();
            pending.push(start);
            while (!pending.isEmpty()) {
                int x = pending.pop();
                for (int[] p : adj.get(x)) {
                    int y = p[0], d = p[1];
                    if (!visited[y]) {
                        visited[y] = true;
                        pending.push(y);
                        if (d == -1) toTurn.add(new int[]{y, x});
                    }
                }
            }
            answer[start] = toTurn.size();
        }
        return answer;
    }
}
