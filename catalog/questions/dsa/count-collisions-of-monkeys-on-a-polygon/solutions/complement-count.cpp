class Solution {
public:
    int monkeyMove(int n) {
        const long long MOD = 1000000007LL;
        long long total = 1, ways = 2;
        int blocks = n;
        while (blocks > 0) {
            if (blocks % 2 == 1) {
                long long product = total * ways;
                total = product % MOD;
            }
            ways = ways * ways % MOD;
            blocks /= 2;
        }
        return (int)((total - 2 + MOD) % MOD);
    }
};
