class Solution {
    public int[][] buildMatrix(int k, int[][] rowConditions, int[][] colConditions) {
        int[] rows = orderOf(k, rowConditions);
        int[] cols = orderOf(k, colConditions);
        // A number never taken waits on another one never taken, so the rules loop.
        if (rows.length < k || cols.length < k) return new int[0][0];
        int[] rowOf = new int[k + 1];
        int[] colOf = new int[k + 1];
        for (int i = 0; i < k; i++) {
            rowOf[rows[i]] = i;
            colOf[cols[i]] = i;
        }
        int[][] grid = new int[k][k];
        for (int v = 1; v <= k; v++) {
            int row = rowOf[v], col = colOf[v];
            grid[row][col] = v;
        }
        return grid;
    }

    private int[] orderOf(int k, int[][] conditions) {
        List<List<Integer>> after = new ArrayList<>();  // the numbers each one must come before
        for (int v = 0; v <= k; v++) after.add(new ArrayList<>());
        int[] waiting = new int[k + 1];  // how many rules each number still waits on
        for (int[] rule : conditions) {
            after.get(rule[0]).add(rule[1]);
            waiting[rule[1]]++;
        }
        Deque<Integer> ready = new ArrayDeque<>();
        for (int v = 1; v <= k; v++) {
            if (waiting[v] == 0) ready.add(v);
        }
        int[] order = new int[k];
        int count = 0;
        while (!ready.isEmpty()) {
            int number = ready.poll();
            order[count++] = number;
            for (int later : after.get(number)) {
                if (--waiting[later] == 0) ready.add(later);
            }
        }
        return Arrays.copyOf(order, count);
    }
}
