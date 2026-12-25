class Solution {
public:
    int countPairings(int n) {
        const long long MOD = 1000000007LL;
        long long prev = 1, cur = 1;  // counts for 0 and 1 friends
        for (int k = 2; k <= n; k++) {
            long long partners = k - 1;  // who friend k could pair with
            long long ways = (cur + partners * prev) % MOD;
            prev = cur;
            cur = ways;
        }
        return (int)cur;
    }
};
