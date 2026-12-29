class Solution {
    public List<List<Integer>> removeLeaves(int[] tree) {
        List<Integer> value = new ArrayList<>();
        List<List<Integer>> children = new ArrayList<>();
        value.add(tree[0]);
        children.add(new ArrayList<>());
        int pos = 1;
        for (int u = 0; u < value.size(); u++) {
            int count = tree[pos++];
            for (int j = 0; j < count; j++) {
                value.add(tree[pos++]);
                children.add(new ArrayList<>());
                children.get(u).add(value.size() - 1);
            }
        }
        List<List<Integer>> levels = new ArrayList<>();
        if (children.get(0).isEmpty()) return levels;
        List<Integer> level = new ArrayList<>(Arrays.asList(0));
        while (!level.isEmpty()) {
            List<Integer> row = new ArrayList<>();
            for (int u : level) row.add(value.get(u));
            levels.add(row);
            List<Integer> next = new ArrayList<>();
            for (int parent : level)
                for (int c : children.get(parent))
                    if (!children.get(c).isEmpty()) next.add(c);
            level = next;
        }
        return levels;
    }
}
