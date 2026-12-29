class Solution {
    public int minMoves(int[] arr) {
        int n = arr.length;
        int[] pos = new int[n + 1];
        for (int i = 0; i < n; i++) pos[arr[i]] = i;
        int best = 1, run = 1;
        for (int v = 2; v <= n; v++) {
            int before = pos[v - 1];
            int here = pos[v];
            run = before < here ? run + 1 : 1;
            best = Math.max(best, run);
        }
        int moves = n - best;
        return moves;
    }
}
