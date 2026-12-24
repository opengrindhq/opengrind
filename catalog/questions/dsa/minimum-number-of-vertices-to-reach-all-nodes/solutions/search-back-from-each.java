import java.util.*;

class Solution {
    public int[] findSmallestSetOfVertices(int n, int[][] edges) {
        List<List<Integer>> parents = new ArrayList<>();
        for (int v = 0; v < n; v++) parents.add(new ArrayList<>());
        for (int[] e : edges) parents.get(e[1]).add(e[0]);
        List<Integer> starts = new ArrayList<>();
        for (int v = 0; v < n; v++) {
            // Walk backwards from v over every node that leads into it.
            Set<Integer> seen = new HashSet<>();
            seen.add(v);
            Deque<Integer> stack = new ArrayDeque<>();
            stack.push(v);
            while (!stack.isEmpty()) {
                int w = stack.pop();
                for (int p : parents.get(w)) {
                    if (seen.add(p)) stack.push(p);
                }
            }
            int others = seen.size() - 1;
            if (others == 0) starts.add(v);
        }
        return starts.stream().mapToInt(Integer::intValue).toArray();
    }
}
