import java.util.ArrayList;
import java.util.Collections;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

class Leaderboard {
    // player id -> total score
    private final Map<Integer, Integer> totals = new HashMap<>();

    public Leaderboard() {}

    public void addScore(int playerId, int score) {
        int before = totals.getOrDefault(playerId, 0);
        totals.put(playerId, before + score);
    }

    public int top(int k) {
        List<Integer> ranked = new ArrayList<>(totals.values());
        Collections.sort(ranked, Collections.reverseOrder());
        int topSum = 0;
        for (int i = 0; i < k; i++) topSum += ranked.get(i);
        return topSum;
    }

    public void reset(int playerId) {
        totals.put(playerId, 0);
    }
}
