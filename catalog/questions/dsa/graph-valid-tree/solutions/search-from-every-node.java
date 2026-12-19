import java.util.ArrayDeque;
import java.util.ArrayList;
import java.util.Deque;
import java.util.HashSet;
import java.util.List;
import java.util.Set;

class Solution {
    public boolean validTree(int n, int[][] edges) {
        if (edges.length != n - 1) {
            return false;
        }
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) {
            adj.add(new ArrayList<>());
        }
        for (int[] e : edges) {
            int a = e[0], b = e[1];
            adj.get(a).add(b);
            adj.get(b).add(a);
        }
        for (int start = 0; start < n; start++) {
            Set<Integer> seen = new HashSet<>();
            seen.add(start);
            Deque<Integer> stack = new ArrayDeque<>();
            stack.push(start);
            int count = 1;
            while (!stack.isEmpty()) {
                int u = stack.pop();
                for (int v : adj.get(u)) {
                    if (!seen.contains(v)) {
                        seen.add(v);
                        count++;
                        stack.push(v);
                    }
                }
            }
            if (count != n) {
                return false;
            }
        }
        return true;
    }
}
