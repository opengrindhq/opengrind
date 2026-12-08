class Solution {
    public int heightAfterDeletions(int[] parent, int[] deleted) {
        int n = parent.length;
        boolean[] gone = new boolean[n];
        for (int v : deleted) gone[v] = true;
        List<List<Integer>> children = new ArrayList<>();
        for (int i = 0; i < n; i++) children.add(new ArrayList<>());
        for (int v = 1; v < n; v++) children.get(parent[v]).add(v);
        int best = 0;
        Deque<int[]> stack = new ArrayDeque<>();
        stack.push(new int[]{0, 1});
        while (!stack.isEmpty()) {
            int[] top = stack.pop();
            best = Math.max(best, top[1]);
            for (int c : children.get(top[0])) {
                stack.push(new int[]{c, gone[c] ? top[1] : top[1] + 1});
            }
        }
        return best;
    }
}
