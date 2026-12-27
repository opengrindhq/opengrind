import java.util.*;

class Solution {
    public int countBiconnected(int n, int[][] edges) {
        List<List<int[]>> adj = new ArrayList<>();
        for (int i = 0; i <= n; i++) adj.add(new ArrayList<>());
        int[] group = new int[edges.length]; // group[i]: the component edge i is in so far
        int count = 0;
        for (int e = 0; e < edges.length; e++) {
            int u = edges[e][0], v = edges[e][1];
            List<Integer> path = findPath(adj, v, u); // the edges on a way from v to u, empty if there is none
            Set<Integer> joined = new HashSet<>();
            for (int i : path) joined.add(group[i]);
            for (int i = 0; !joined.isEmpty() && i < e; i++) {
                if (joined.contains(group[i])) group[i] = e;
            }
            group[e] = e;
            count += 1 - joined.size();
            adj.get(u).add(new int[] {v, e});
            adj.get(v).add(new int[] {u, e});
        }
        return count;
    }

    private List<Integer> findPath(List<List<int[]>> adj, int start, int goal) {
        int[][] came = new int[adj.size()][]; // the node and the edge we reached each node by
        came[start] = new int[] {0, -1};
        List<Integer> queue = new ArrayList<>(List.of(start));
        for (int k = 0; k < queue.size(); k++) { // queue grows as it is read
            int here = queue.get(k);
            for (int[] next : adj.get(here)) {
                int to = next[0], e = next[1];
                if (came[to] == null) {
                    came[to] = new int[] {here, e};
                    queue.add(to);
                }
            }
        }
        List<Integer> path = new ArrayList<>();
        if (came[goal] != null) {
            while (goal != start) {
                path.add(came[goal][1]);
                goal = came[goal][0];
            }
        }
        return path;
    }
}
