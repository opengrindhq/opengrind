class Solution {
public:
    int countClosedWalks(int n) {
        const long long MOD = 1000000007LL;
        long long atO = 1, atOther = 0;
        for (int i = 0; i < n; i++) {
            long long nextO = (3 * atOther) % MOD;
            long long nextOther = (atO + 2 * atOther) % MOD;
            atO = nextO;
            atOther = nextOther;
        }
        return (int)atO;
    }
};
