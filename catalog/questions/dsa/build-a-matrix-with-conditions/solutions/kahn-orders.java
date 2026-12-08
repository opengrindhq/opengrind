class Solution {
    public int[][] buildMatrix(int k, int[][] rowConditions, int[][] colConditions) {
        int[] rows = topoOrder(k, rowConditions);
        int[] cols = topoOrder(k, colConditions);
        if (rows.length < k || cols.length < k) return new int[0][0];
        int[] rowOf = new int[k + 1];
        int[] colOf = new int[k + 1];
        for (int i = 0; i < k; i++) {
            rowOf[rows[i]] = i;
            colOf[cols[i]] = i;
        }
        int[][] grid = new int[k][k];
        for (int v = 1; v <= k; v++) grid[rowOf[v]][colOf[v]] = v;
        return grid;
    }

    // Numbers that nothing must sit above come first; placing one frees the numbers it must sit above.
    private int[] topoOrder(int k, int[][] conditions) {
        List<List<Integer>> belowOf = new ArrayList<>();
        for (int v = 0; v <= k; v++) belowOf.add(new ArrayList<>());
        int[] waiting = new int[k + 1];
        for (int[] c : conditions) {
            belowOf.get(c[0]).add(c[1]);
            waiting[c[1]]++;
        }
        Deque<Integer> ready = new ArrayDeque<>();
        for (int v = 1; v <= k; v++) {
            if (waiting[v] == 0) ready.add(v);
        }
        int[] order = new int[k];
        int count = 0;
        while (!ready.isEmpty()) {
            int v = ready.poll();
            order[count++] = v;
            for (int w : belowOf.get(v)) {
                if (--waiting[w] == 0) ready.add(w);
            }
        }
        return Arrays.copyOf(order, count);
    }
}
