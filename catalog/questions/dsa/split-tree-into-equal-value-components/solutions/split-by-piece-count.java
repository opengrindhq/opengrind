class Solution {
    public int componentValue(int[] nums, int[][] edges) {
        int n = nums.length;
        int total = 0;
        for (int x : nums) total += x;

        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }

        int[] parent = new int[n];
        Arrays.fill(parent, -1);
        boolean[] seen = new boolean[n];
        int[] order = new int[n];
        int filled = 0;
        Deque<Integer> todo = new ArrayDeque<>();
        seen[0] = true;
        todo.push(0);
        while (!todo.isEmpty()) {
            int v = todo.pop();
            order[filled++] = v;
            for (int u : adj.get(v)) {
                if (!seen[u]) {
                    seen[u] = true;
                    parent[u] = v;
                    todo.push(u);
                }
            }
        }

        for (int pieces = n; pieces >= 1; pieces--) {
            if (total % pieces != 0) continue;
            int target = total / pieces;
            int[] left = nums.clone();
            int cuts = 0;
            boolean ok = true;
            for (int i = n - 1; i >= 0; i--) {
                int v = order[i];
                if (left[v] > target) {
                    ok = false;
                    break;
                }
                if (left[v] == target) {
                    cuts++;
                    left[v] = 0;
                }
                if (parent[v] != -1) left[parent[v]] += left[v];
            }
            if (ok && cuts == pieces) return pieces - 1;
        }
        return 0;
    }
}
