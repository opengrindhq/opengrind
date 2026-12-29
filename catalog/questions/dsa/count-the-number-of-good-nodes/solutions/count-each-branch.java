class Solution {
    public int countGoodNodes(int[][] edges) {
        int n = edges.length + 1;
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }

        // Walk down from the root, recording each node's parent.
        int[] parent = new int[n];
        Arrays.fill(parent, -1);
        Deque<Integer> todo = new ArrayDeque<>();
        todo.push(0);
        while (!todo.isEmpty()) {
            int cur = todo.pop();
            for (int nxt : adj.get(cur)) {
                if (nxt != parent[cur]) {
                    parent[nxt] = cur;
                    todo.push(nxt);
                }
            }
        }

        int good = 0;
        for (int node = 0; node < n; node++) {
            // Walk down each child branch and count its nodes. `below` lists every node walked for this one.
            List<Integer> below = new ArrayList<>();
            List<Integer> sizes = new ArrayList<>();
            for (int child : adj.get(node)) {
                if (child == parent[node]) continue;
                List<Integer> branch = new ArrayList<>();
                branch.add(child);
                for (int i = 0; i < branch.size(); i++) {
                    int cur = branch.get(i);
                    for (int nxt : adj.get(cur)) {
                        if (nxt != parent[cur]) branch.add(nxt);
                    }
                }
                below.addAll(branch);
                sizes.add(branch.size());
            }
            boolean same = true;
            for (int size : sizes) {
                if (size != sizes.get(0)) same = false;
            }
            if (same) good++;
        }
        return good;
    }
}
