class Solution {
    public int[] climbLeaderboard(int[] leaderboard, int[] scores) {
        int[] distinct = new int[leaderboard.length];
        int size = 0;
        for (int s : leaderboard) {
            if (size == 0 || distinct[size - 1] != s) distinct[size++] = s;
        }
        int above = size;
        int[] ranks = new int[scores.length];
        for (int i = 0; i < scores.length; i++) {
            while (above > 0 && distinct[above - 1] <= scores[i]) above--;
            ranks[i] = above + 1;
        }
        return ranks;
    }
}
