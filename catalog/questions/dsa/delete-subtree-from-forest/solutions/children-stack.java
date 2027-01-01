class Solution {
    public List<Integer> deleteSubtree(int[] parents, int target) {
        int n = parents.length;
        List<List<Integer>> children = new ArrayList<>();
        for (int i = 0; i < n; i++) children.add(new ArrayList<>());
        for (int i = 0; i < n; i++) {
            int parent = parents[i];
            if (parent != -1) children.get(parent).add(i);
        }
        boolean[] removed = new boolean[n];
        Deque<Integer> stack = new ArrayDeque<>();
        stack.push(target);
        while (!stack.isEmpty()) {
            int node = stack.pop();
            removed[node] = true;
            List<Integer> below = children.get(node);
            for (int child : below) stack.push(child);
        }
        List<Integer> kept = new ArrayList<>();
        for (int i = 0; i < n; i++) {
            if (!removed[i]) kept.add(i);
        }
        return kept;
    }
}
