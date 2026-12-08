class Solution {
    public int maximumDetonation(int[][] bombs) {
        int n = bombs.length;
        int best = 0;
        for (int start = 0; start < n; start++) {
            boolean[] seen = new boolean[n];
            Deque<Integer> queue = new ArrayDeque<>();
            seen[start] = true;
            queue.add(start);
            int count = 0;
            while (!queue.isEmpty()) {
                int i = queue.poll();
                count++;
                for (int j = 0; j < n; j++) {
                    if (seen[j]) continue;
                    long dx = (long) bombs[i][0] - bombs[j][0];
                    long dy = (long) bombs[i][1] - bombs[j][1];
                    long r = bombs[i][2];
                    if (dx * dx + dy * dy <= r * r) {
                        seen[j] = true;
                        queue.add(j);
                    }
                }
            }
            best = Math.max(best, count);
        }
        return best;
    }
}
