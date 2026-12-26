class Solution {
public:
    int countDerangements(int n) {
        const long long MOD = 1000000007LL;
        // Zero items have one derangement and one item has none; each step needs only the two counts before it.
        long long prev2 = 1, prev1 = 0;
        for (int k = 2; k <= n; k++) {
            int places = k - 1;  // item k can take any place but its own
            long long both = (prev1 + prev2) % MOD;
            long long next = places * both % MOD;
            prev2 = prev1;
            prev1 = next;
        }
        return (int)prev1;
    }
};
