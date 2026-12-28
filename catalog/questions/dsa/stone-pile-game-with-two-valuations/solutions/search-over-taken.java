class Solution {
    private int[] aliceValues;
    private int[] bobValues;
    private final Map<Integer, Integer> memo = new HashMap<>();

    public int stonePileResult(int[] aliceValues, int[] bobValues) {
        this.aliceValues = aliceValues;
        this.bobValues = bobValues;
        return Integer.signum(lead(0, true));
    }

    // The mover's points minus the other player's, from the stones still in the pile, with best play.
    private int lead(int taken, boolean aliceToMove) {
        if (memo.containsKey(taken)) return memo.get(taken);
        int[] values = aliceToMove ? aliceValues : bobValues;
        int best = Integer.MIN_VALUE;
        for (int i = 0; i < values.length; i++) {
            if ((taken >> i & 1) == 1) continue;
            int gain = values[i];
            int reply = lead(taken | 1 << i, !aliceToMove); // the other player's lead after this take
            best = Math.max(best, gain - reply);
        }
        if (best == Integer.MIN_VALUE) best = 0; // no stones left
        memo.put(taken, best);
        return best;
    }
}
