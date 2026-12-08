class Solution {
public:
    int countHousePlacements(int n) {
        const long long MOD = 1000000007LL;
        long long prev = 1, cur = 2;
        for (int i = 1; i < n; i++) {
            long long next = (prev + cur) % MOD;
            prev = cur;
            cur = next;
        }
        return (int)(cur * cur % MOD);
    }
};
