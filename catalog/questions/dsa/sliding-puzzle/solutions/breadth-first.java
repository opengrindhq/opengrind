class Solution {
    public int slidingPuzzle(int[][] board) {
        // A board is written as six digits: the top row, then the bottom row.
        StringBuilder digits = new StringBuilder();
        for (int[] row : board)
            for (int tile : row) digits.append(tile);
        String start = digits.toString();
        String goal = "123450";
        // The cells next to each cell, numbered 0 to 5 across the top row and then the bottom row.
        int[][] neighbours = {{1, 3}, {0, 2, 4}, {1, 5}, {0, 4}, {1, 3, 5}, {2, 4}};
        Map<String, Integer> steps = new HashMap<>();
        Deque<String> waiting = new ArrayDeque<>();
        steps.put(start, 0);
        waiting.add(start);
        while (!waiting.isEmpty()) {
            String state = waiting.poll();
            if (state.equals(goal)) return steps.get(state);
            int zero = state.indexOf('0');
            for (int other : neighbours[zero]) {
                char[] cells = state.toCharArray();
                cells[zero] = cells[other];
                cells[other] = '0';
                String nxt = new String(cells);
                if (!steps.containsKey(nxt)) {
                    steps.put(nxt, steps.get(state) + 1);
                    waiting.add(nxt);
                }
            }
        }
        return -1;
    }
}
