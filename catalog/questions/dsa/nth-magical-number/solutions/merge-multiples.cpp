class Solution {
public:
    int nthMagicalNumber(int n, int a, int b) {
        const long long MOD = 1000000007LL;
        long long next_a = a, next_b = b;
        long long last = 0;
        for (int place = 1; place <= n; place++) {
            if (next_a < next_b) {
                last = next_a;
                next_a += a;
            } else if (next_b < next_a) {
                last = next_b;
                next_b += b;
            } else {
                // A common multiple is one magical number, so advance both lists.
                last = next_a;
                next_a += a;
                next_b += b;
            }
        }
        return (int)(last % MOD);
    }
};
