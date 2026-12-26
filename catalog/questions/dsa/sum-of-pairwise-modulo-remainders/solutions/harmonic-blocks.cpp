class Solution {
public:
    int pairwiseModSum(int n) {
        const long long MOD = 1000000007LL;
        long long total = 0;
        for (long long i = 1; i <= n; i++) {
            long long q = n / i, r = n % i;
            long long smaller = i * (n - i);  // i mod j is i for every j above i
            long long blocks = (q - 1) * i * (i - 1) / 2;  // full blocks of j mod i: 0 to i - 1 each
            long long leftover = r * (r + 1) / 2;  // the leftover of j mod i: 0 to r
            total = (total + smaller + blocks + leftover) % MOD;
        }
        return (int)((2 * total) % MOD);
    }
};
