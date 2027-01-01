class Solution {
    private int[] bfs(List<List<Integer>> adj, int n, int start) {
        int[] dist = new int[n];
        Arrays.fill(dist, -1);
        dist[start] = 0;
        ArrayDeque<Integer> queue = new ArrayDeque<>();
        queue.add(start);
        while (!queue.isEmpty()) {
            int x = queue.poll();
            for (int y : adj.get(x)) {
                if (dist[y] < 0) {
                    dist[y] = dist[x] + 1;
                    queue.add(y);
                }
            }
        }
        return dist;
    }

    public List<List<Integer>> constructGridLayout(int n, int[][] edges) {
        List<List<Integer>> adj = new ArrayList<>();
        for (int v = 0; v < n; v++) adj.add(new ArrayList<>());
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }

        int end = -1;
        for (int v = 0; v < n && end < 0; v++) {
            if (adj.get(v).size() == 1) end = v;
        }
        if (end >= 0) {
            List<Integer> line = new ArrayList<>();
            int prev = -1, cur = end;
            while (true) {
                line.add(cur);
                int next = -1;
                for (int w : adj.get(cur)) {
                    if (w != prev) {
                        next = w;
                        break;
                    }
                }
                if (next < 0) break;
                prev = cur;
                cur = next;
            }
            List<List<Integer>> single = new ArrayList<>();
            single.add(line);
            return single;
        }

        int corner = -1;
        for (int v = 0; v < n && corner < 0; v++) {
            if (adj.get(v).size() == 2) corner = v;
        }
        int[] distA = bfs(adj, n, corner);
        int farthest = 0;
        for (int d : distA) farthest = Math.max(farthest, d);
        long total = farthest + 2L;
        long diff = Math.round(Math.sqrt((double) (total * total - 4L * n)));
        int cols = (int) ((total + diff) / 2);
        int rows = n / cols;
        int other = -1;
        for (int v = 0; v < n && other < 0; v++) {
            if (adj.get(v).size() == 2 && distA[v] == cols - 1) other = v;
        }
        int[] distB = bfs(adj, n, other);
        int[][] grid = new int[rows][cols];
        for (int v = 0; v < n; v++) {
            int col = (distA[v] - distB[v] + cols - 1) / 2;
            int row = distA[v] - col;
            grid[row][col] = v;
        }
        List<List<Integer>> out = new ArrayList<>();
        for (int[] line : grid) {
            List<Integer> row = new ArrayList<>();
            for (int x : line) row.add(x);
            out.add(row);
        }
        return out;
    }
}
