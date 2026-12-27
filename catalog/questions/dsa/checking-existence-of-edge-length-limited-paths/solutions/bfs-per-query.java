import java.util.*;

class Solution {
    public boolean[] distanceLimitedPathsExist(int n, int[][] edgeList, int[][] queries) {
        List<List<int[]>> graph = new ArrayList<>();
        for (int i = 0; i < n; i++) {
            graph.add(new ArrayList<>());
        }
        for (int[] e : edgeList) {
            int u = e[0], v = e[1], dist = e[2];
            graph.get(u).add(new int[] {v, dist});
            graph.get(v).add(new int[] {u, dist});
        }
        boolean[] answer = new boolean[queries.length];
        for (int i = 0; i < queries.length; i++) {
            int p = queries[i][0], q = queries[i][1], limit = queries[i][2];
            boolean[] seen = new boolean[n];
            seen[p] = true;
            Deque<Integer> waiting = new ArrayDeque<>();
            waiting.add(p);
            boolean found = false;
            while (!waiting.isEmpty()) {
                int node = waiting.poll();
                if (node == q) {
                    found = true;
                    break;
                }
                for (int[] edge : graph.get(node)) {
                    int nxt = edge[0], dist = edge[1];
                    if (dist < limit && !seen[nxt]) {
                        seen[nxt] = true;
                        waiting.add(nxt);
                    }
                }
            }
            answer[i] = found;
        }
        return answer;
    }
}
