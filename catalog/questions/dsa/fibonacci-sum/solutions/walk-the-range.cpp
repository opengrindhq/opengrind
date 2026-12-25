class Solution {
public:
    int fibRangeSum(int n, int m) {
        const long long MOD = 1000000007LL;
        long long a = 0, b = 1;
        long long total = 0;
        for (int i = 0; i <= m; ++i) {
            if (i >= n) {
                total = (total + a) % MOD;
            }
            long long next = (a + b) % MOD;
            a = b;
            b = next;
        }
        return (int)total;
    }
};
