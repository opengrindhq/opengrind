class Solution {
public:
    int nthTerm(int n) {
        const long long MOD = 1000000007LL;
        long long older = 1, newer = 1;
        for (int position = 2; position <= n; position++) {
            long long value = (2 * newer + 3 * older) % MOD;
            older = newer;
            newer = value;
        }
        return (int)newer;
    }
};
