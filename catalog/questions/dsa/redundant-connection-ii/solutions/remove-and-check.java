import java.util.ArrayDeque;
import java.util.ArrayList;
import java.util.Deque;
import java.util.List;

class Solution {
    public int[] findRedundantDirectedConnection(int[][] edges) {
        int n = edges.length;
        for (int skip = n - 1; skip >= 0; skip--) {
            // Build the graph without this edge.
            int[] parentCount = new int[n + 1];
            List<List<Integer>> children = new ArrayList<>();
            for (int i = 0; i <= n; i++) {
                children.add(new ArrayList<>());
            }
            for (int index = 0; index < n; index++) {
                if (index != skip) {
                    int u = edges[index][0], v = edges[index][1];
                    parentCount[v]++;
                    children.get(u).add(v);
                }
            }
            // A rooted tree: nobody has two parents, one node has none, and it reaches every node.
            List<Integer> crowded = new ArrayList<>();
            List<Integer> roots = new ArrayList<>();
            for (int node = 1; node <= n; node++) {
                if (parentCount[node] > 1) crowded.add(node);
                if (parentCount[node] == 0) roots.add(node);
            }
            List<Integer> reached = new ArrayList<>();
            if (crowded.isEmpty() && roots.size() == 1) {
                Deque<Integer> stack = new ArrayDeque<>();
                stack.push(roots.get(0));
                while (!stack.isEmpty()) {
                    int node = stack.pop();
                    reached.add(node);
                    for (int child : children.get(node)) {
                        stack.push(child);
                    }
                }
            }
            if (reached.size() == n) {
                return edges[skip];
            }
        }
        return new int[0];
    }
}
