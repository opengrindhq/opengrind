import java.util.*;

class Solution {
    private List<List<Integer>> adj;

    public int countStrongComponents(int n, int[][] edges) {
        adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) adj.get(e[0]).add(e[1]);
        boolean[][] reach = new boolean[n][];
        for (int v = 0; v < n; v++) reach[v] = reachableFrom(v, n);
        int[] group = new int[n];
        Arrays.fill(group, -1);
        int count = 0;
        for (int v = 0; v < n; v++) {
            if (group[v] != -1) continue;
            count++;
            List<Integer> members = new ArrayList<>();
            for (int u = 0; u < n; u++) {
                if (group[u] == -1 && reach[v][u] && reach[u][v]) {
                    group[u] = count;
                    members.add(u);
                }
            }
        }
        return count;
    }

    private boolean[] reachableFrom(int start, int n) {
        boolean[] seen = new boolean[n];
        seen[start] = true;
        Deque<Integer> stack = new ArrayDeque<>();
        stack.push(start);
        while (!stack.isEmpty()) {
            int v = stack.pop();
            for (int to : adj.get(v)) {
                if (!seen[to]) {
                    seen[to] = true;
                    stack.push(to);
                }
            }
        }
        return seen;
    }
}
