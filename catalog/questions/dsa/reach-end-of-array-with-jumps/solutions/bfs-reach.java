class Solution {
    public boolean canReachEnd(boolean[] cells, int m) {
        int n = cells.length;
        boolean[] seen = new boolean[n];
        seen[0] = true;
        ArrayDeque<Integer> queue = new ArrayDeque<>();
        queue.add(0);
        while (!queue.isEmpty()) {
            int i = queue.poll();
            if (i == n - 1) return true;
            int[] next = {i + 1, i - 1, i + m};
            for (int j : next) {
                if (j >= 0 && j < n && cells[j] && !seen[j]) {
                    seen[j] = true;
                    queue.add(j);
                }
            }
        }
        return false;
    }
}
