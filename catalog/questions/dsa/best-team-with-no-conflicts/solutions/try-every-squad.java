import java.util.ArrayList;
import java.util.List;

class Solution {
    public int bestTeamScore(int[] scores, int[] ages) {
        int n = scores.length;
        int best = 0;
        // Each bit of mask says whether that player is in the squad. A mask has room for 62 players.
        for (long mask = 1; mask < (1L << n); mask++) {
            List<Integer> squad = new ArrayList<>();
            for (int i = 0; i < n; i++) {
                if (((mask >> i) & 1) == 1) squad.add(i);
            }
            boolean clash = false;
            for (int i : squad) {
                for (int j : squad) {
                    if (ages[i] < ages[j] && scores[i] > scores[j]) clash = true;
                }
            }
            if (clash) continue;
            int total = 0;
            for (int i : squad) total += scores[i];
            best = Math.max(best, total);
        }
        return best;
    }
}
