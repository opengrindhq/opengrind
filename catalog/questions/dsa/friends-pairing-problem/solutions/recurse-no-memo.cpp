class Solution {
public:
    int countPairings(int n) {
        const long long MOD = 1000000007LL;
        if (n <= 1) return 1;  // nobody: do nothing. One friend: single.
        long long ways = 0;
        for (int group = 1; group <= 2; group++) {  // the last friend is single, or in a pair
            long long choices = group == 1 ? 1 : n - 1;  // a pair needs a partner
            int left = n - group;
            long long rest = countPairings(left);
            long long total = (ways + choices * rest) % MOD;
            ways = total;
        }
        return (int)ways;
    }
};
