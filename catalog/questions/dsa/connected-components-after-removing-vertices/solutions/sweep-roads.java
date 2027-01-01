class Solution {
    public List<List<Integer>> componentsAfterRemoval(int n, int[][] edges, int[] invaders) {
        boolean[] gone = new boolean[n];
        for (int v : invaders) gone[v] = true;
        boolean[] grouped = new boolean[n];
        List<List<Integer>> result = new ArrayList<>();
        for (int start = 0; start < n; start++) {
            if (gone[start] || grouped[start]) continue;
            grouped[start] = true;
            List<Integer> group = new ArrayList<>();
            group.add(start);
            boolean grew = true;
            while (grew) {
                grew = false;
                for (int[] e : edges) {
                    int u = e[0], v = e[1];
                    if (gone[u] || gone[v] || grouped[u] == grouped[v]) continue;
                    // One end is in the group and the other isn't: pull that one in.
                    int joined = grouped[u] ? v : u;
                    grouped[joined] = true;
                    group.add(joined);
                    grew = true;
                }
            }
            Collections.sort(group);
            result.add(group);
        }
        return result;
    }
}
