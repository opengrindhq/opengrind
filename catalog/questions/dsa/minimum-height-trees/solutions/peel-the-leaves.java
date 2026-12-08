class Solution {
    public List<Integer> findMinHeightTrees(int n, int[][] edges) {
        List<Integer> all = new ArrayList<>();
        if (n <= 2) {
            for (int v = 0; v < n; v++) all.add(v);
            return all;
        }
        List<Set<Integer>> adj = new ArrayList<>();
        for (int v = 0; v < n; v++) adj.add(new HashSet<>());
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }
        List<Integer> leaves = new ArrayList<>();
        for (int v = 0; v < n; v++) {
            if (adj.get(v).size() == 1) leaves.add(v);
        }

        int remaining = n;
        // Each round removes every current leaf. Stop once one or two nodes are left: those are the centre.
        while (remaining > 2) {
            remaining -= leaves.size();
            List<Integer> nextLeaves = new ArrayList<>();
            for (int leaf : leaves) {
                for (int neighbour : adj.get(leaf)) {
                    adj.get(neighbour).remove(leaf);
                    if (adj.get(neighbour).size() == 1) nextLeaves.add(neighbour);
                }
            }
            leaves = nextLeaves;
        }
        return leaves;
    }
}
