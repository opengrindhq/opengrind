import java.util.*;

class Solution {
    public int[] minimumCost(int n, int[][] edges, int[][] query) {
        // Every weight is below 2^17, so ANDing a weight into 17 set bits gives that weight.
        final int allBits = (1 << 17) - 1;
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }
        int[] answers = new int[query.length];
        for (int q = 0; q < query.length; q++) {
            int s = query[q][0], t = query[q][1];
            // Find everything reachable from s, again for each query.
            boolean[] seen = new boolean[n];
            seen[s] = true;
            Deque<Integer> stack = new ArrayDeque<>();
            stack.push(s);
            while (!stack.isEmpty()) {
                int x = stack.pop();
                for (int y : adj.get(x)) {
                    if (!seen[y]) {
                        seen[y] = true;
                        stack.push(y);
                    }
                }
            }
            if (!seen[t]) {
                answers[q] = -1;
                continue;
            }
            // A walk can use every link in the reachable piece, and each one can only clear bits.
            int cost = allBits;
            for (int[] e : edges) {
                int u = e[0], w = e[2];
                if (seen[u]) cost &= w;
            }
            answers[q] = cost;
        }
        return answers;
    }
}
