class Solution {
    public int leastBricks(int[][] wall) {
        // Positions can pass 2^31, so the running total is a long.
        Map<Long, Integer> joins = new HashMap<>();
        int best = 0;
        for (int[] row : wall) {
            long position = 0;
            // The last brick ends at the wall's side, which is not a join.
            for (int i = 0; i + 1 < row.length; i++) {
                position += row[i];
                int count = joins.merge(position, 1, Integer::sum);
                best = Math.max(best, count);
            }
        }
        return wall.length - best;
    }
}
