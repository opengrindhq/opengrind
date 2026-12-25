import java.util.*;

class Solution {
    public int[][] findBridges(int n, int[][] edges) {
        List<int[]> found = new ArrayList<>();
        for (int skip = 0; skip < edges.length; skip++) {
            List<List<Integer>> adj = new ArrayList<>();
            for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
            for (int idx = 0; idx < edges.length; idx++) {
                if (idx != skip) {
                    int a = edges[idx][0], b = edges[idx][1];
                    adj.get(a).add(b);
                    adj.get(b).add(a);
                }
            }
            boolean[] seen = new boolean[n];
            seen[0] = true;
            Deque<Integer> stack = new ArrayDeque<>();
            stack.push(0);
            while (!stack.isEmpty()) {
                int v = stack.pop();
                for (int to : adj.get(v)) {
                    if (!seen[to]) {
                        seen[to] = true;
                        stack.push(to);
                    }
                }
            }
            List<Integer> reached = new ArrayList<>();
            for (int v = 0; v < n; v++) {
                if (seen[v]) reached.add(v);
            }
            int a = edges[skip][0], b = edges[skip][1];
            if (reached.size() < n) {
                found.add(new int[] {Math.min(a, b), Math.max(a, b)});
            }
        }
        found.sort((x, y) -> x[0] != y[0] ? Integer.compare(x[0], y[0]) : Integer.compare(x[1], y[1]));
        return found.toArray(new int[0][]);
    }
}
