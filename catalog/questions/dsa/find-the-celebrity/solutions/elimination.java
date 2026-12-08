class Solution {
    public int findCelebrity(int[][] graph) {
        int n = graph.length;
        int cand = 0;
        for (int i = 1; i < n; i++) {
            if (graph[cand][i] == 1) cand = i;
        }
        for (int i = 0; i < n; i++) {
            if (i != cand && (graph[cand][i] == 1 || graph[i][cand] == 0)) return -1;
        }
        return cand;
    }
}
