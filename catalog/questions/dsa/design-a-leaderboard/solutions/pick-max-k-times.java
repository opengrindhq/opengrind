import java.util.HashMap;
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
        int[] left = new int[totals.size()];  // a copy, so the real totals stay as they are
        int count = 0;
        for (int value : totals.values()) left[count++] = value;
        int topSum = 0;
        for (int pick = 0; pick < k; pick++) {
            int best = 0;
            for (int i = 1; i < left.length; i++) {
                if (left[i] > left[best]) best = i;
            }
            int picked = left[best];
            topSum += picked;
            left[best] = -1;  // used; every real total is at least 0
        }
        return topSum;
    }

    public void reset(int playerId) {
        totals.put(playerId, 0);
    }
}
