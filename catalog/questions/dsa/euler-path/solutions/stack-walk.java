class Solution {
    public int[] eulerPath(int n, int[][] edges) {
        int m = edges.length;
        List<List<int[]>> adj = new ArrayList<>();
        for (int v = 0; v < n; v++) adj.add(new ArrayList<>());
        int[] deg = new int[n];
        for (int i = 0; i < m; i++) {
            int u = edges[i][0], v = edges[i][1];
            adj.get(u).add(new int[]{v, i});
            adj.get(v).add(new int[]{u, i});
            deg[u]++;
            deg[v]++;
        }
        List<Integer> odd = new ArrayList<>();
        for (int v = 0; v < n; v++)
            if (deg[v] % 2 == 1) odd.add(v);
        if (odd.size() != 0 && odd.size() != 2) return new int[]{-1};
        int start = odd.isEmpty() ? edges[0][0] : odd.get(0);
        boolean[] used = new boolean[m];
        int[] ptr = new int[n];
        Deque<Integer> pending = new ArrayDeque<>();
        pending.push(start);
        List<Integer> walk = new ArrayList<>();
        while (!pending.isEmpty()) {
            int v = pending.peek();
            List<int[]> out = adj.get(v);
            while (ptr[v] < out.size() && used[out.get(ptr[v])[1]]) ptr[v]++;
            if (ptr[v] == out.size()) {
                walk.add(pending.pop());
            } else {
                int[] step = out.get(ptr[v]);
                used[step[1]] = true;
                pending.push(step[0]);
            }
        }
        if (walk.size() != m + 1) return new int[]{-1};
        int[] result = new int[walk.size()];
        for (int i = 0; i < walk.size(); i++) result[i] = walk.get(walk.size() - 1 - i);
        return result;
    }
}
