class Solution {
    public int countKnownRanks(int n, int[] winners, int[] losers) {
        int others = n - 1;
        boolean[][] beats = new boolean[n][n];
        for (int m = 0; m < winners.length; m++) {
            beats[winners[m]][losers[m]] = true;
        }
        // Each player takes a turn as the middle of a chain: everyone who beats mid also beats everyone mid beats.
        for (int mid = 0; mid < n; mid++) {
            List<Integer> beatMid = new ArrayList<>();
            List<Integer> midBeats = new ArrayList<>();
            for (int q = 0; q < n; q++) {
                if (beats[q][mid]) beatMid.add(q);
                if (beats[mid][q]) midBeats.add(q);
            }
            for (int i : beatMid) {
                for (int j : midBeats) {
                    beats[i][j] = true;
                }
            }
        }
        int count = 0;
        for (int p = 0; p < n; p++) {
            List<Integer> ahead = new ArrayList<>();
            List<Integer> behind = new ArrayList<>();
            for (int q = 0; q < n; q++) {
                if (beats[q][p]) ahead.add(q);
                if (beats[p][q]) behind.add(q);
            }
            int linked = ahead.size() + behind.size();
            if (linked == others) count++;
        }
        return count;
    }
}
