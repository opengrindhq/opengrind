class Solution {
    public int minDays(int n) {
        Map<Integer, Integer> memo = new HashMap<>();
        memo.put(0, 0);
        memo.put(1, 1);
        return days(n, memo);
    }

    // Eat the leftover oranges one at a time, then take the half or the two thirds, and count that day.
    int days(int pile, Map<Integer, Integer> memo) {
        Integer known = memo.get(pile);
        if (known != null) return known;
        int best = 1 + Math.min(pile % 2 + days(pile / 2, memo), pile % 3 + days(pile / 3, memo));
        memo.put(pile, best);
        return best;
    }
}
