class Solution {
public:
    int countNonSquareRectangles(int n) {
        const long long MOD = 1000000007LL;
        long long pairs = (long long)n * (n + 1) / 2;
        long long total = pairs * pairs % MOD;
        long long squares = (long long)n * (n + 1) * (2LL * n + 1) / 6 % MOD;
        return (int)((total - squares + MOD) % MOD);
    }
};
