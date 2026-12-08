class Solution {
    public int slidingPuzzle(int[][] board) {
        StringBuilder startKey = new StringBuilder();
        for (int[] row : board)
            for (int v : row) startKey.append(v);
        String start = startKey.toString();
        String goal = "123450";
        // The cells next to each cell, numbered 0 to 5 across the top row and then the bottom row.
        int[][] neighbours = {{1, 3}, {0, 2, 4}, {1, 5}, {0, 4}, {1, 3, 5}, {2, 4}};
        Map<String, Integer> steps = new HashMap<>();
        Deque<String> pending = new ArrayDeque<>();
        steps.put(start, 0);
        pending.add(start);
        while (!pending.isEmpty()) {
            String state = pending.poll();
            if (state.equals(goal)) return steps.get(state);
            int zero = state.indexOf('0');
            for (int other : neighbours[zero]) {
                char[] next = state.toCharArray();
                char tmp = next[zero];
                next[zero] = next[other];
                next[other] = tmp;
                String nextKey = new String(next);
                if (!steps.containsKey(nextKey)) {
                    steps.put(nextKey, steps.get(state) + 1);
                    pending.add(nextKey);
                }
            }
        }
        return -1;
    }
}
