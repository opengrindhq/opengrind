class Solution {
public:
    int nthTerm(int n, int a, int r) {
        const long long MOD = 1000000007LL;
        long long value = a % MOD;
        for (int i = 0; i < n - 1; i++) {
            value = value * r % MOD;
        }
        return (int)value;
    }
};
