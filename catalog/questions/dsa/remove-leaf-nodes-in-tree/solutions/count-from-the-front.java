class Solution {
    public List<List<Integer>> removeLeaves(int[] tree) {
        // Nodes are numbered in the order the list names them. Node u's entry is its child count and its children's values.
        List<Integer> value = new ArrayList<>();
        List<Integer> depth = new ArrayList<>();
        List<List<Integer>> levels = new ArrayList<>();
        value.add(tree[0]);
        depth.add(0);
        for (int u = 0; u < value.size(); u++) {
            int node = value.get(u);
            // Entries have different lengths, so step over the u entries before this one.
            int pos = 1;
            for (int k = 0; k < u; k++) pos += 1 + tree[pos];
            int count = tree[pos];
            for (int j = 0; j < count; j++) {
                value.add(tree[pos + 1 + j]);
                depth.add(depth.get(u) + 1);
            }
            // A count of 0 is a leaf, so it is left out.
            if (count > 0) {
                if (depth.get(u) == levels.size()) levels.add(new ArrayList<>());
                levels.get(depth.get(u)).add(node);
            }
        }
        return levels;
    }
}
