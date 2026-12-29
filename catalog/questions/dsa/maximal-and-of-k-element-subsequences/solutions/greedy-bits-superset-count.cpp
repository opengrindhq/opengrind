#include <vector>
using namespace std;

class Solution {
public:
    vector<int> maxAndCount(vector<int>& nums, int k) {
        const long long MOD = 1000000007LL;
        long long ans = 0;
        for (int b = 30; b >= 0; b--) {
            long long cand = ans | (1LL << b);  // the bits kept so far, plus this one
            int cnt = 0;
            for (int x : nums) {
                if ((x & cand) == cand) cnt++;
            }
            if (cnt >= k) ans = cand;
        }
        long long m = 0;
        for (int x : nums) {
            if ((x & ans) == ans) m++;
        }
        // Picks of k out of m: the picks in order, divided by the orders of one pick.
        long long num = 1, den = 1;
        for (long long i = 0; i < k; i++) {
            long long left = m - i;  // values still free for the next place
            num = num * (left % MOD) % MOD;
            den = den * ((i + 1) % MOD) % MOD;
        }
        long long count = num * power(den, MOD - 2, MOD) % MOD;
        return {(int)ans, (int)count};
    }

private:
    static long long power(long long b, long long e, long long mod) {
        long long r = 1;
        b %= mod;
        while (e > 0) {
            if (e & 1) r = r * b % mod;
            b = b * b % mod;
            e >>= 1;
        }
        return r;
    }
};
