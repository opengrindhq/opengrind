class Solution {
    public int leastBricks(int[][] wall) {
        // Positions can pass 2^31, so the running total is a long.
        Map<Long, Integer> joins = new HashMap<>(); // position -> how many rows have a join there
        int best = 0;
        for (int[] row : wall) {
            long position = 0;
            // The last brick ends at the wall's side, which is not a join.
            for (int i = 0; i + 1 < row.length; i++) {
                int brick = row[i];
                position += brick;
                int count = joins.merge(position, 1, Integer::sum);
                best = Math.max(best, count);
            }
        }
        int crossed = wall.length - best;
        return crossed;
    }
}
