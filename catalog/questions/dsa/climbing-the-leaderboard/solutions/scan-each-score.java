import java.util.HashSet;
import java.util.Set;

class Solution {
    public int[] climbLeaderboard(int[] leaderboard, int[] scores) {
        int[] ranks = new int[scores.length];
        for (int i = 0; i < scores.length; i++) {
            Set<Integer> above = new HashSet<>();
            for (int x : leaderboard) {
                if (x > scores[i]) above.add(x);
            }
            ranks[i] = above.size() + 1;
        }
        return ranks;
    }
}
