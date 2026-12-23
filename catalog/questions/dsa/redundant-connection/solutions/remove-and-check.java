import java.util.ArrayDeque;
import java.util.ArrayList;
import java.util.Deque;
import java.util.HashSet;
import java.util.List;
import java.util.Set;

class Solution {
    public int[] findRedundantConnection(int[][] edges) {
        int n = edges.length;
        for (int skip = n - 1; skip >= 0; skip--) {
            // Build the graph without this edge, then check that every node is still reachable from node 1.
            List<List<Integer>> adjacency = new ArrayList<>();
            for (int i = 0; i <= n; i++) {
                adjacency.add(new ArrayList<>());
            }
            for (int index = 0; index < n; index++) {
                if (index != skip) {
                    int a = edges[index][0], b = edges[index][1];
                    adjacency.get(a).add(b);
                    adjacency.get(b).add(a);
                }
            }
            Set<Integer> seen = new HashSet<>();
            seen.add(1);
            Deque<Integer> stack = new ArrayDeque<>();
            stack.push(1);
            while (!stack.isEmpty()) {
                int node = stack.pop();
                for (int nxt : adjacency.get(node)) {
                    if (!seen.contains(nxt)) {
                        seen.add(nxt);
                        stack.push(nxt);
                    }
                }
            }
            if (seen.size() == n) {
                return edges[skip];
            }
        }
        return new int[0];
    }
}
