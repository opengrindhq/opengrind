class Solution {
    public List<List<Integer>> constructGridLayout(int n, int[][] edges) {
        List<List<Integer>> adj = new ArrayList<>();
        for (int v = 0; v < n; v++) adj.add(new ArrayList<>());
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }

        // Only one size, and the same size turned on its side, has this many touching pairs.
        int cols = 1;
        while (cols < n && (n % cols != 0 || 2 * n - cols - n / cols != edges.length)) cols++;
        int rows = n / cols;

        int[][] grid = new int[rows][cols];
        for (int[] line : grid) Arrays.fill(line, -1);
        boolean[] used = new boolean[n];
        List<ArrayDeque<Integer>> options = new ArrayList<>(); // for each cell reached: the nodes still to try there
        int cell = 0;
        while (0 <= cell && cell < n) {
            int row = cell / cols, col = cell % cols;
            int above = row > 0 ? grid[row - 1][col] : -1;
            int left = col > 0 ? grid[row][col - 1] : -1;
            if (options.size() == cell) {
                // First time here: keep the unused nodes joined to both cells already filled beside it.
                ArrayDeque<Integer> fits = new ArrayDeque<>();
                if (cell == 0) {
                    for (int v = 0; v < n; v++) fits.add(v);
                } else {
                    for (int v : adj.get(above >= 0 ? above : left)) {
                        if (!used[v] && (left < 0 || adj.get(v).contains(left))) fits.add(v);
                    }
                }
                options.add(fits);
            } else {
                // Back here: the node in this cell led nowhere, so take it out.
                used[grid[row][col]] = false;
                grid[row][col] = -1;
            }
            if (!options.get(cell).isEmpty()) {
                int node = options.get(cell).poll();
                grid[row][col] = node;
                used[node] = true;
                cell++;
            } else {
                options.remove(options.size() - 1);
                cell--;
            }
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
