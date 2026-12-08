class Solution {
    public int countKnownRanks(int n, int[] winners, int[] losers) {
        boolean[][] beats = new boolean[n][n];
        for (int i = 0; i < winners.length; i++) beats[winners[i]][losers[i]] = true;
        for (int k = 0; k < n; k++)
            for (int i = 0; i < n; i++)
                if (beats[i][k])
                    for (int j = 0; j < n; j++)
                        if (beats[k][j]) beats[i][j] = true;
        int count = 0;
        for (int p = 0; p < n; p++) {
            int linked = 0;
            for (int q = 0; q < n; q++)
                if (q != p && (beats[p][q] || beats[q][p])) linked++;
            if (linked == n - 1) count++;
        }
        return count;
    }
}
