class Solution {
public:
    int countTilings(long long n) {
        const long long MOD = 1000000007LL;
        // The counts for the two widths before `width`. A board with no columns has one covering: no dominoes.
        long long twoBack = 1, oneBack = 1;
        for (long long width = 2; width <= n; width++) {
            // The last column is a vertical domino (one column fewer) or ends a horizontal pair (two fewer).
            long long ways = (oneBack + twoBack) % MOD;
            twoBack = oneBack;
            oneBack = ways;
        }
        return (int)oneBack;
    }
};
