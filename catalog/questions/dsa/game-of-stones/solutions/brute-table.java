import java.util.ArrayList;
import java.util.List;

class Solution {
    public String[] gameOfStones(int[] stones) {
        String[] answers = new String[stones.length];
        for (int i = 0; i < stones.length; i++) {
            int n = stones[i];
            // win[m]: does the player to move win from a pile of m stones? The empty pile loses.
            boolean[] win = new boolean[n + 1];
            for (int m = 1; m <= n; m++) {
                List<Integer> moves = new ArrayList<>();
                moves.add(1);
                for (int k = 2; k <= m; k += 2) moves.add(k);
                for (int k : moves) {
                    if (!win[m - k]) {
                        win[m] = true;
                        break;
                    }
                }
            }
            answers[i] = win[n] ? "First" : "Second";
        }
        return answers;
    }
}
