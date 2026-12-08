class Solution {
    public int[] deleteSubtree(int[] parents, int target) {
        int n = parents.length;
        List<List<Integer>> children = new ArrayList<>();
        for (int i = 0; i < n; i++) children.add(new ArrayList<>());
        for (int i = 0; i < n; i++) {
            if (parents[i] != -1) children.get(parents[i]).add(i);
        }
        boolean[] removed = new boolean[n];
        Deque<Integer> stack = new ArrayDeque<>();
        stack.push(target);
        while (!stack.isEmpty()) {
            int node = stack.pop();
            removed[node] = true;
            for (int c : children.get(node)) stack.push(c);
        }
        int count = 0;
        for (boolean r : removed) {
            if (!r) count++;
        }
        int[] kept = new int[count];
        int k = 0;
        for (int i = 0; i < n; i++) {
            if (!removed[i]) kept[k++] = i;
        }
        return kept;
    }
}
