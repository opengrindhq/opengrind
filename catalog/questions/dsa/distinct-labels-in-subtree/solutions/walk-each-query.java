class Solution {
    public int[] distinctInSubtrees(int[] parent, int[] labels, int[] queries) {
        int n = parent.length;
        List<List<Integer>> children = new ArrayList<>();
        for (int i = 0; i < n; i++) children.add(new ArrayList<>());
        for (int v = 1; v < n; v++) children.get(parent[v]).add(v);
        int[] answers = new int[queries.length];
        for (int q = 0; q < queries.length; q++) {
            int u = queries[q];
            List<Integer> subtree = new ArrayList<>(); // the nodes found so far; it grows as we walk it
            subtree.add(u);
            Set<Integer> seen = new HashSet<>();
            for (int i = 0; i < subtree.size(); i++) {
                int v = subtree.get(i);
                seen.add(labels[v]);
                subtree.addAll(children.get(v));
            }
            answers[q] = seen.size();
        }
        return answers;
    }
}
