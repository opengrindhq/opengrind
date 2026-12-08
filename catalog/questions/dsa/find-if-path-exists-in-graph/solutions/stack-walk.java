class Solution {
    public boolean validPath(int n, int[][] edges, int source, int destination) {
        List<List<Integer>> neighbours = new ArrayList<>();
        for (int i = 0; i < n; i++) {
            neighbours.add(new ArrayList<>());
        }
        for (int[] edge : edges) {
            neighbours.get(edge[0]).add(edge[1]);
            neighbours.get(edge[1]).add(edge[0]);
        }
        boolean[] seen = new boolean[n];
        seen[source] = true;
        Deque<Integer> pending = new ArrayDeque<>();
        pending.push(source);
        while (!pending.isEmpty()) {
            int vertex = pending.pop();
            if (vertex == destination) {
                return true;
            }
            for (int next : neighbours.get(vertex)) {
                if (!seen[next]) {
                    seen[next] = true;
                    pending.push(next);
                }
            }
        }
        return false;
    }
}
