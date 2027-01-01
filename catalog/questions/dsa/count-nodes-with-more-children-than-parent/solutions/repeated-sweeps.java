class Solution {
    public int countNodes(int n, int[][] edges) {
        int[] parent = new int[n];
        boolean[] reached = new boolean[n];
        reached[0] = true;
        List<Integer> found = new ArrayList<>();
        found.add(0);
        while (!found.isEmpty()) {
            // One sweep over all the pairs. Stop after a sweep that finds nothing new.
            found.clear();
            for (int[] e : edges) {
                int a = e[0], b = e[1];
                if (reached[a] == reached[b]) continue;
                int up = reached[a] ? a : b;
                int node = reached[a] ? b : a;
                parent[node] = up;
                reached[node] = true;
                found.add(node);
            }
        }
        int[] children = new int[n];
        for (int v = 1; v < n; v++) children[parent[v]]++;
        int count = 0;
        for (int v = 1; v < n; v++) {
            int mine = children[v];
            int above = children[parent[v]];
            if (mine > above) count++;
        }
        return count;
    }
}
