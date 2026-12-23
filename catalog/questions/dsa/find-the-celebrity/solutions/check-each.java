class Solution {
    public int findCelebrity(int[][] graph) {
        int n = graph.length;
        for (int c = 0; c < n; c++) {
            boolean passes = true;
            for (int i = 0; i < n; i++) {
                if (i == c) continue;
                int knows = graph[c][i];  // a celebrity knows nobody else
                int known = graph[i][c];  // everyone else knows a celebrity
                if (knows == 1 || known == 0) {
                    passes = false;
                    break;
                }
            }
            if (passes) return c;
        }
        return -1;
    }
}
