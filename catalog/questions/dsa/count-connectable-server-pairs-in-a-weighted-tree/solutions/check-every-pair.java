class Solution {
    public int[] countPairsOfConnectableServers(int[][] edges, int signalSpeed) {
        int n = edges.length + 1;
        List<List<int[]>> adj = new ArrayList<>();
        for (int v = 0; v < n; v++) {
            adj.add(new ArrayList<>());
        }
        for (int[] e : edges) {
            adj.get(e[0]).add(new int[] {e[1], e[2]});
            adj.get(e[1]).add(new int[] {e[0], e[2]});
        }
        int[] answer = new int[n];
        for (int center = 0; center < n; center++) {
            // Walk the tree from the center to learn each server's distance and the route back to the center.
            int[] parent = new int[n];
            Arrays.fill(parent, -1);
            long[] dist = new long[n];
            List<Integer> order = new ArrayList<>();
            order.add(center);
            for (int k = 0; k < order.size(); k++) {
                int v = order.get(k);
                for (int[] next : adj.get(v)) {
                    if (next[0] != parent[v]) {
                        parent[next[0]] = v;
                        dist[next[0]] = dist[v] + next[1];
                        order.add(next[0]);
                    }
                }
            }
            List<Integer> good = new ArrayList<>();
            for (int v = 0; v < n; v++) {
                if (v != center && dist[v] % signalSpeed == 0) {
                    good.add(v);
                }
            }
            int count = 0;
            for (int i = 0; i < good.size(); i++) {
                for (int j = i + 1; j < good.size(); j++) {
                    if (Collections.disjoint(route(good.get(i), parent), route(good.get(j), parent))) {
                        count++;
                    }
                }
            }
            answer[center] = count;
        }
        return answer;
    }

    // The cables on the way from server v back to the center, each as the text "smaller-larger".
    private Set<String> route(int v, int[] parent) {
        Set<String> cables = new HashSet<>();
        while (parent[v] != -1) {
            cables.add(Math.min(v, parent[v]) + "-" + Math.max(v, parent[v]));
            v = parent[v];
        }
        return cables;
    }
}
