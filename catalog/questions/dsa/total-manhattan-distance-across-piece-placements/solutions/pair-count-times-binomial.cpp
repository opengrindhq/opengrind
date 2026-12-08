using namespace std;

class Solution {
public:
    int distanceSum(int m, int n, int k) {
        const long long mod = 1000000007LL;
        long long M = m, N = n;
        long long cells = M * N;
        long long ordered = N * N * (M * (M * M - 1) / 3) + M * M * (N * (N * N - 1) / 3);
        long long pairTotal = ordered / 2;

        long long num = 1, den = 1;
        for (long long i = 0; i < (long long)k - 2; i++) {
            num = num * ((cells - 2 - i) % mod) % mod;
            den = den * (i + 1) % mod;
        }
        long long inv = 1, base = den, e = mod - 2;
        while (e > 0) {
            if (e & 1) inv = inv * base % mod;
            base = base * base % mod;
            e >>= 1;
        }
        long long ways = num * inv % mod;
        return (int)(pairTotal % mod * ways % mod);
    }
};
