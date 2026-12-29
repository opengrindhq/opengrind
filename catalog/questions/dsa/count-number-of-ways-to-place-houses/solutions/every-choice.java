class Solution {
    private static final long MOD = 1000000007L;

    // How many ways the first `plots` plots of one side can be filled.
    private long patterns(int plots) {
        if (plots == 0) return 1;  // no plot is left to choose for: one finished pattern
        long empty = patterns(plots - 1);               // the last plot is left empty
        long house = patterns(Math.max(plots - 2, 0));  // a house on the last plot, so the plot before it stays empty
        long total = (empty + house) % MOD;
        return total;
    }

    public int countHousePlacements(int n) {
        long side = patterns(n);
        return (int) (side * side % MOD);
    }
}
