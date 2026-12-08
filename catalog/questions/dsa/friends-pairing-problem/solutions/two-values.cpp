class Solution {
public:
    int countPairings(int n) {
        const long long MOD = 1000000007LL;
        long long prev = 1, cur = 1;
        for (int k = 2; k <= n; k++) {
            long long next = (cur + (long long)(k - 1) * prev) % MOD;
            prev = cur;
            cur = next;
        }
        return (int)cur;
    }
};
