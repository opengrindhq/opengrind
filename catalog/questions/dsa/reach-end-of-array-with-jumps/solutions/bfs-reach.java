class Solution {
    public boolean canReachEnd(boolean[] cells, int m) {
        int n = cells.length;
        boolean[] seen = new boolean[n];
        seen[0] = true;
        ArrayDeque<Integer> waiting = new ArrayDeque<>();
        waiting.add(0);
        while (!waiting.isEmpty()) {
            int i = waiting.poll();
            if (i == n - 1) return true;
            int right = i + 1;
            int left = i - 1;
            int jump = i + m;
            for (int j : new int[]{right, left, jump}) {
                if (j >= 0 && j < n && cells[j] && !seen[j]) {
                    seen[j] = true;
                    waiting.add(j);
                }
            }
        }
        return false;
    }
}
