class Solution {
    public boolean[] isAncestor(int[] parent, int[] xs, int[] ys) {
        int n = parent.length;
        List<List<Integer>> children = new ArrayList<>();
        for (int i = 0; i < n; i++) children.add(new ArrayList<>());
        int root = -1;
        for (int v = 0; v < n; v++) {
            if (parent[v] == -1) root = v;
            else children.get(parent[v]).add(v);
        }
        int[] tin = new int[n];
        int[] tout = new int[n];
        int timer = 0;
        Deque<int[]> stack = new ArrayDeque<>();
        stack.push(new int[]{root, 0});
        while (!stack.isEmpty()) {
            int[] top = stack.pop();
            int v = top[0];
            if (top[1] == 1) {
                tout[v] = timer;
                continue;
            }
            tin[v] = timer++;
            stack.push(new int[]{v, 1});
            for (int c : children.get(v)) stack.push(new int[]{c, 0});
        }
        boolean[] answer = new boolean[xs.length];
        for (int i = 0; i < xs.length; i++) {
            int x = xs[i], y = ys[i];
            int first = tin[x], end = tout[x];
            int at = tin[y];
            boolean inside = first <= at && at < end;
            answer[i] = inside;
        }
        return answer;
    }
}
