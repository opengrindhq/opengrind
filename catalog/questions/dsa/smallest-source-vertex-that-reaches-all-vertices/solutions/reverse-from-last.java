class Solution {
    public int smallestSourceVertex(int n, int[][] edges) {
        List<List<Integer>> out = new ArrayList<>();
        List<List<Integer>> back = new ArrayList<>();
        for (int i = 0; i < n; i++) {
            out.add(new ArrayList<>());
            back.add(new ArrayList<>());
        }
        for (int[] e : edges) {
            out.get(e[0]).add(e[1]);
            back.get(e[1]).add(e[0]);
        }

        // One depth-first pass over every vertex, written without recursion. The last vertex to finish is the candidate.
        boolean[] seen = new boolean[n];
        int[] nxt = new int[n];
        int last = 0;
        for (int root = 0; root < n; root++) {
            if (seen[root]) continue;
            seen[root] = true;
            Deque<Integer> stack = new ArrayDeque<>();
            stack.push(root);
            while (!stack.isEmpty()) {
                int u = stack.peek();
                if (nxt[u] < out.get(u).size()) {
                    int w = out.get(u).get(nxt[u]++);
                    if (!seen[w]) {
                        seen[w] = true;
                        stack.push(w);
                    }
                } else {
                    stack.pop();
                    last = u;
                }
            }
        }

        boolean[] forward = reach(n, out, last);
        for (boolean ok : forward) {
            if (!ok) return -1;
        }
        // Every vertex that reaches the candidate also reaches everything, so the smallest one is the answer.
        boolean[] canReach = reach(n, back, last);
        for (int v = 0; v < n; v++) {
            if (canReach[v]) return v;
        }
        return -1;
    }

    private boolean[] reach(int n, List<List<Integer>> adj, int start) {
        boolean[] mark = new boolean[n];
        mark[start] = true;
        Deque<Integer> todo = new ArrayDeque<>();
        todo.push(start);
        while (!todo.isEmpty()) {
            int u = todo.pop();
            for (int w : adj.get(u)) {
                if (!mark[w]) {
                    mark[w] = true;
                    todo.push(w);
                }
            }
        }
        return mark;
    }
}
