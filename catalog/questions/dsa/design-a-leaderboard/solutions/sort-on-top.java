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
        totals.merge(playerId, score, Integer::sum);
    }

    public int top(int k) {
        List<Integer> all = new ArrayList<>(totals.values());
        Collections.sort(all, Collections.reverseOrder());
        int sum = 0;
        for (int i = 0; i < k; i++) sum += all.get(i);
        return sum;
    }

    public void reset(int playerId) {
        totals.put(playerId, 0);
    }
}
