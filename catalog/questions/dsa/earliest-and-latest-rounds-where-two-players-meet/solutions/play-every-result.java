import java.util.ArrayList;
import java.util.Collections;
import java.util.List;

class Solution {
    private int n, firstPlayer, secondPlayer;

    public int[] earliestAndLatest(int n, int firstPlayer, int secondPlayer) {
        this.n = n;
        this.firstPlayer = firstPlayer;
        this.secondPlayer = secondPlayer;
        List<Integer> row = new ArrayList<>();
        for (int player = 1; player <= n; player++) row.add(player);
        return play(row, 1);
    }

    private boolean isOurs(int player) {
        return player == firstPlayer || player == secondPlayer;
    }

    // The earliest and latest round our two can meet, from this row of players on.
    private int[] play(List<Integer> row, int roundNumber) {
        int size = row.size();
        List<Integer> sure = new ArrayList<>(); // players who go on whatever happens
        List<int[]> openGames = new ArrayList<>(); // games between two other players
        if (size % 2 == 1) sure.add(row.get(size / 2));
        for (int i = 0; i < size / 2; i++) {
            int front = row.get(i), back = row.get(size - 1 - i);
            if (isOurs(front) && isOurs(back)) return new int[]{roundNumber, roundNumber};
            if (isOurs(front)) sure.add(front);
            else if (isOurs(back)) sure.add(back);
            else openGames.add(new int[]{front, back});
        }
        int early = n, late = 0;
        // Each number below 2 ^ openGames.size() picks one winner from each open game, one binary digit a game.
        for (int mix = 0; mix < (1 << openGames.size()); mix++) {
            List<Integer> nextRow = new ArrayList<>(sure);
            for (int k = 0; k < openGames.size(); k++) {
                int picked = openGames.get(k)[(mix >> k) & 1];
                nextRow.add(picked);
            }
            Collections.sort(nextRow);
            int[] sub = play(nextRow, roundNumber + 1);
            int soonest = sub[0], last = sub[1];
            early = Math.min(early, soonest);
            late = Math.max(late, last);
        }
        return new int[]{early, late};
    }
}
