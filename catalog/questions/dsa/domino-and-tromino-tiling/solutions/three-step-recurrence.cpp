class Solution {
public:
    int numTilings(int n) {
        const long long MOD = 1000000007LL;
        // The counts for the three widths before `width`. An empty board has one cover: no tiles.
        long long threeBack = 0, twoBack = 0, oneBack = 1;
        for (int width = 1; width <= n; width++) {
            // One cover for one column, two covers for two.
            long long count = width <= 2 ? width : (2 * oneBack + threeBack) % MOD;
            threeBack = twoBack;
            twoBack = oneBack;
            oneBack = count;
        }
        return (int)oneBack;
    }
};
