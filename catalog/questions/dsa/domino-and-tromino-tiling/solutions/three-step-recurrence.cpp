class Solution {
public:
    int numTilings(int n) {
        const long long MOD = 1000000007LL;
        if (n <= 2) return n == 1 ? 1 : 2;
        long long threeBack = 1, twoBack = 1, oneBack = 2;
        for (int i = 3; i <= n; i++) {
            long long current = (2 * oneBack + threeBack) % MOD;
            threeBack = twoBack;
            twoBack = oneBack;
            oneBack = current;
        }
        return (int)oneBack;
    }
};
