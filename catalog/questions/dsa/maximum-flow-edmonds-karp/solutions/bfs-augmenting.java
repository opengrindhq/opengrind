class Solution {
    public int maxFlow(int[][] capacity, int source, int sink) {
        int n = capacity.length;
        int[][] residual = new int[n][];
        for (int i = 0; i < n; i++) {
            residual[i] = capacity[i].clone();
        }
        int total = 0;
        while (true) {
            int[] parent = new int[n];
            Arrays.fill(parent, -1);
            parent[source] = source;
            ArrayDeque<Integer> queue = new ArrayDeque<>();
            queue.add(source);
            while (!queue.isEmpty() && parent[sink] == -1) {
                int u = queue.poll();
                for (int v = 0; v < n; v++) {
                    if (parent[v] == -1 && residual[u][v] > 0) {
                        parent[v] = u;
                        queue.add(v);
                    }
                }
            }
            if (parent[sink] == -1) {
                return total;
            }
            ArrayList<Integer> route = new ArrayList<>();
            for (int v = sink; v != source; v = parent[v]) {
                route.add(v);
            }
            route.add(source);
            Collections.reverse(route);
            int push = Integer.MAX_VALUE;
            for (int i = 1; i < route.size(); i++) {
                push = Math.min(push, residual[route.get(i - 1)][route.get(i)]);
            }
            for (int i = 1; i < route.size(); i++) {
                int u = route.get(i - 1), v = route.get(i);
                residual[u][v] -= push;
                residual[v][u] += push;
            }
            total += push;
        }
    }
}
