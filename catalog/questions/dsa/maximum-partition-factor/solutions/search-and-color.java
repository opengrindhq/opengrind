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
        return lo;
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
                for (int v = 0; v < n; v++) {
                    if (v == u || Math.abs(xs[u] - xs[v]) + Math.abs(ys[u] - ys[v]) >= d) continue;
                    if (color[v] == -1) {
                        color[v] = 1 - color[u];
                        stack.push(v);
                    } else if (color[v] == color[u]) {
                        return false;
                    }
                }
            }
        }
        return true;
    }
}
