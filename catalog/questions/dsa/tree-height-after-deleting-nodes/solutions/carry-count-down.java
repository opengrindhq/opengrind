class Solution {
    public int heightAfterDeletions(int[] parent, int[] deleted) {
        int n = parent.length;
        boolean[] gone = new boolean[n];
        for (int d : deleted) gone[d] = true;
        List<List<Integer>> children = new ArrayList<>();
        for (int i = 0; i < n; i++) children.add(new ArrayList<>());
        for (int i = 1; i < n; i++) children.get(parent[i]).add(i);
        int best = 0;
        Deque<int[]> stack = new ArrayDeque<>();
        stack.push(new int[]{0, 1});
        while (!stack.isEmpty()) {
            int[] top = stack.pop();
            int v = top[0], count = top[1];
            best = Math.max(best, count);
            for (int c : children.get(v)) {
                int passed = gone[c] ? count : count + 1;
                stack.push(new int[]{c, passed});
            }
        }
        return best;
    }
}
