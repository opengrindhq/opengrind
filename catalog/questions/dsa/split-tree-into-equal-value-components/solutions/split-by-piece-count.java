class Solution {
    public int componentValue(int[] nums, int[][] edges) {
        int n = nums.length;
        int total = 0;
        for (int x : nums) total += x;

        List<List<Integer>> neighbors = new ArrayList<>();
        for (int i = 0; i < n; i++) neighbors.add(new ArrayList<>());
        for (int[] e : edges) {
            neighbors.get(e[0]).add(e[1]);
            neighbors.get(e[1]).add(e[0]);
        }

        // Root the tree at node 0. Every node comes before its children in `order`.
        int[] parent = new int[n];
        Arrays.fill(parent, -1);
        boolean[] seen = new boolean[n];
        int[] order = new int[n];
        int filled = 0;
        Deque<Integer> todo = new ArrayDeque<>();
        seen[0] = true;
        todo.push(0);
        while (!todo.isEmpty()) {
            int node = todo.pop();
            order[filled++] = node;
            for (int nxt : neighbors.get(node)) {
                if (!seen[nxt]) {
                    seen[nxt] = true;
                    parent[nxt] = node;
                    todo.push(nxt);
                }
            }
        }

        for (int pieces = n; pieces >= 1; pieces--) {
            int rest = total % pieces;
            if (rest != 0) continue;
            int target = total / pieces;
            int[] left = nums.clone();  // left[v]: the worth of v and what is still joined below it
            int cuts = 0;
            boolean ok = true;
            for (int i = n - 1; i >= 0; i--) {
                int v = order[i];
                int held = left[v];
                int p = parent[v];
                if (held > target) {
                    ok = false;
                    break;
                }
                if (held == target) {
                    cuts++;
                    left[v] = 0;
                }
                if (p != -1) left[p] += left[v];
            }
            if (ok && cuts == pieces) return pieces - 1;
        }
        return 0;
    }
}
