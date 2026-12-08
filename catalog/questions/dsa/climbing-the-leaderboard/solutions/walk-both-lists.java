class Solution {
    public int[] climbLeaderboard(int[] leaderboard, int[] scores) {
        int[] distinct = new int[leaderboard.length];
        int size = 0;
        for (int s : leaderboard) {
            if (size == 0 || distinct[size - 1] != s) distinct[size++] = s;
        }
        int top = size;
        int[] ranks = new int[scores.length];
        for (int i = 0; i < scores.length; i++) {
            while (top > 0 && distinct[top - 1] <= scores[i]) top--;
            ranks[i] = top + 1;
        }
        return ranks;
    }
}
