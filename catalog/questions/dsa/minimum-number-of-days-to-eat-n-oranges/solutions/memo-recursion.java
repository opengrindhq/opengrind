class Solution {
    private Map<Integer, Integer> memo;

    public int minDays(int n) {
        // Every pile reached from n is n divided by some product of 2s and 3s, rounded down: a few hundred at most.
        memo = new HashMap<>();
        memo.put(0, 0);
        memo.put(1, 1);
        int result = days(n);
        return result;
    }

    private int days(int pile) {
        Integer known = memo.get(pile);
        if (known != null) return known;
        int best = pile;  // one orange a day always works
        for (int parts = 2; parts <= 3; parts++) {
            int extra = pile % parts;  // eaten one a day, so the rest splits evenly
            int kept = pile / parts;   // what the bite leaves: a half or a third
            int after = days(kept);
            int total = extra + 1 + after;
            best = Math.min(best, total);
        }
        memo.put(pile, best);
        return best;
    }
}
