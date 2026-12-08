class Solution {
public:
    int priceOnDay(int a, int b, int n) {
        const long long MOD = 1000000007LL;
        long long prev = a, cur = b;
        for (int i = 3; i <= n; i++) {
            long long next = (prev + cur + prev * cur) % MOD;
            prev = cur;
            cur = next;
        }
        return (int)cur;
    }
};
