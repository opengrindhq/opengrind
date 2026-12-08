import java.util.*;

class Solution {
    public int minimumScore(int[] nums, int[][] edges) {
        int n = nums.length;
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) {
            adj.add(new ArrayList<>());
        }
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }
        // Root the tree at node 0. Each subtree is one contiguous block of this visiting order.
        int[] parent = new int[n], position = new int[n], order = new int[n], size = new int[n];
        int[] subtreeXor = nums.clone();
        boolean[] seen = new boolean[n];
        Arrays.fill(parent, -1);
        Arrays.fill(size, 1);
        seen[0] = true;
        Deque<Integer> stack = new ArrayDeque<>();
        stack.push(0);
        int count = 0;
        while (!stack.isEmpty()) {
            int u = stack.pop();
            position[u] = count;
            order[count++] = u;
            for (int w : adj.get(u)) {
                if (!seen[w]) {
                    seen[w] = true;
                    parent[w] = u;
                    stack.push(w);
                }
            }
        }
        for (int i = n - 1; i >= 0; i--) {
            int u = order[i], p = parent[u];
            if (p >= 0) {
                size[p] += size[u];
                subtreeXor[p] ^= subtreeXor[u];
            }
        }
        int total = subtreeXor[0];

        int best = Integer.MAX_VALUE;
        for (int u = 1; u < n; u++) {
            for (int v = u + 1; v < n; v++) {
                int x, y, z;
                if (below(position, size, u, v)) {
                    x = subtreeXor[v];
                    y = subtreeXor[u] ^ subtreeXor[v];
                    z = total ^ subtreeXor[u];
                } else if (below(position, size, v, u)) {
                    x = subtreeXor[u];
                    y = subtreeXor[v] ^ subtreeXor[u];
                    z = total ^ subtreeXor[v];
                } else {
                    x = subtreeXor[u];
                    y = subtreeXor[v];
                    z = total ^ subtreeXor[u] ^ subtreeXor[v];
                }
                int hi = Math.max(x, Math.max(y, z)), lo = Math.min(x, Math.min(y, z));
                best = Math.min(best, hi - lo);
            }
        }
        return best;
    }

    // True when node v lies inside the subtree of node u.
    private static boolean below(int[] position, int[] size, int u, int v) {
        return position[u] <= position[v] && position[v] < position[u] + size[u];
    }
}
