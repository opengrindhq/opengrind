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
        int[] parent = new int[n], position = new int[n], order = new int[n], size = new int[n], end = new int[n];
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
        // Backwards, so every node below has already been folded in when a node's turn comes.
        for (int i = n - 1; i >= 0; i--) {
            int node = order[i], p = parent[node];
            end[node] = position[node] + size[node];
            if (p >= 0) {
                size[p] += size[node];
                subtreeXor[p] ^= subtreeXor[node];
            }
        }
        int total = subtreeXor[0];

        int best = Integer.MAX_VALUE;
        for (int u = 1; u < n - 1; u++) {
            for (int v = u + 1; v < n; v++) {
                int pieceU, pieceV, rest;
                if (below(position, end, u, v)) {
                    // v hangs below u, so u's piece is its subtree without v's.
                    pieceU = subtreeXor[u] ^ subtreeXor[v];
                    pieceV = subtreeXor[v];
                    rest = total ^ subtreeXor[u];
                } else if (below(position, end, v, u)) {
                    pieceU = subtreeXor[u];
                    pieceV = subtreeXor[v] ^ subtreeXor[u];
                    rest = total ^ subtreeXor[v];
                } else {
                    pieceU = subtreeXor[u];
                    pieceV = subtreeXor[v];
                    rest = total ^ subtreeXor[u] ^ subtreeXor[v];
                }
                int high = Math.max(pieceU, Math.max(pieceV, rest));
                int low = Math.min(pieceU, Math.min(pieceV, rest));
                int score = high - low;
                best = Math.min(best, score);
            }
        }
        return best;
    }

    // True when node v lies inside the subtree of node u.
    private static boolean below(int[] position, int[] end, int u, int v) {
        return position[u] <= position[v] && position[v] < end[u];
    }
}
