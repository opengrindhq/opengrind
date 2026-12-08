class Solution {
    public int maxPoints(int[][] points) {
        int[] done = new int[3];
        for (int[] row : points) {
            int[] next = new int[3];
            for (int j = 0; j < 3; j++) {
                int best = 0;
                for (int k = 0; k < 3; k++) if (k != j) best = Math.max(best, done[k]);
                next[j] = row[j] + best;
            }
            done = next;
        }
        return Math.max(done[0], Math.max(done[1], done[2]));
    }
}
