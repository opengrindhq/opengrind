class Solution {
    public int minMoves(int[] arr) {
        int n = arr.length;
        final int INF = 1000000000;
        // fewest[i][j]: the fewest moves that clear places i to j. An empty stretch has i = j + 1, and stays 0.
        int[][] fewest = new int[n + 1][n];
        // inside[i][j]: moves made between i and j, so that what stays there is a palindrome or nothing.
        int[][] inside = new int[n][n];
        // kept[i][j]: place i stays, alone or with a mate. Moves that take out the others before j.
        int[][] kept = new int[n][n];
        // together[i][j]: moves that clear i to j when i and j leave in the same move.
        int[][] together = new int[n][n];
        for (int i = 0; i < n; i++) {
            Arrays.fill(kept[i], INF);
            Arrays.fill(together[i], INF);
        }
        for (int length = 1; length <= n; length++) {
            for (int i = 0; i + length - 1 < n; i++) {
                int j = i + length - 1;
                if (i < j) {
                    int best = fewest[i + 1][j - 1]; // nothing stays between them
                    for (int stay = i + 1; stay < j; stay++) { // the first value that stays
                        best = Math.min(best, fewest[i + 1][stay - 1] + kept[stay][j]);
                    }
                    inside[i][j] = best;
                }
                int best = INF;
                for (int mate = i; mate < j; mate++) { // mate == i: it stays alone, in the centre
                    if (arr[mate] == arr[i]) best = Math.min(best, inside[i][mate] + fewest[mate + 1][j - 1]);
                }
                kept[i][j] = best;
                if (i == j) together[i][j] = 1;
                else if (arr[i] == arr[j]) together[i][j] = 1 + inside[i][j];
                best = INF;
                for (int last = i; last <= j; last++) { // the last value in the first value's move
                    best = Math.min(best, together[i][last] + fewest[last + 1][j]);
                }
                fewest[i][j] = best;
            }
        }
        return fewest[0][n - 1];
    }
}
