class Solution {
    public int minKnightMoves(int x, int y) {
        int[][] jumps = {{1, 2}, {2, 1}, {2, -1}, {1, -2}, {-1, -2}, {-2, -1}, {-2, 1}, {-1, 2}};
        // A square and its mirror images take the same number of moves, so Math.abs folds the board onto one quarter.
        List<Integer> target = List.of(Math.abs(y), Math.abs(x));
        Set<List<Integer>> newest = new HashSet<>(); // the squares first reached in this round, each a row and a column
        newest.add(List.of(0, 0));
        Set<List<Integer>> seen = new HashSet<>(newest);
        int moves = 0;
        while (!newest.contains(target)) {
            moves++;
            Set<List<Integer>> reached = new HashSet<>();
            for (List<Integer> square : newest) {
                for (int[] jump : jumps) {
                    List<Integer> next = List.of(Math.abs(square.get(0) + jump[1]), Math.abs(square.get(1) + jump[0]));
                    if (!seen.contains(next)) reached.add(next);
                }
            }
            newest = reached;
            seen.addAll(newest);
        }
        return moves;
    }
}
