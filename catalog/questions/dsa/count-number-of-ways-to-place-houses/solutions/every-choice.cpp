class Solution {
    const long long MOD = 1000000007LL;

    // How many ways the first `plots` plots of one side can be filled.
    long long patterns(int plots) {
        if (plots == 0) return 1;  // no plot is left to choose for: one finished pattern
        long long empty = patterns(plots - 1);          // the last plot is left empty
        long long house = patterns(max(plots - 2, 0));  // a house on the last plot, so the plot before it stays empty
        long long total = (empty + house) % MOD;
        return total;
    }

public:
    int countHousePlacements(int n) {
        long long side = patterns(n);
        return (int)(side * side % MOD);
    }
};
