class Solution {
    public int maxPartitionFactor(int[] xs, int[] ys) {
        int n = xs.length;
        if (n == 2) return 0;
        int lo = 0, hi = 40001;
        while (hi - lo > 1) {
            int mid = (lo + hi) / 2;
            if (splittable(xs, ys, mid)) lo = mid;
            else hi = mid;
        }
        int answer = lo; // lo splits, and hi = lo + 1 does not
        return answer;
    }

    private boolean splittable(int[] xs, int[] ys, int d) {
        int n = xs.length;
        int[] color = new int[n];
        Arrays.fill(color, -1);
        for (int start = 0; start < n; start++) {
            if (color[start] != -1) continue;
            color[start] = 0;
            Deque<Integer> stack = new ArrayDeque<>();
            stack.push(start);
            while (!stack.isEmpty()) {
                int u = stack.pop();
                // Too close to u, and not in the other group yet.
                List<Integer> close = new ArrayList<>();
                for (int v = 0; v < n; v++) {
                    if (v != u && Math.abs(xs[u] - xs[v]) + Math.abs(ys[u] - ys[v]) < d && color[v] != 1 - color[u]) close.add(v);
                }
                for (int v : close) {
                    if (color[v] == color[u]) return false;
                    color[v] = 1 - color[u];
                    stack.push(v);
                }
            }
        }
        return true;
    }
}
