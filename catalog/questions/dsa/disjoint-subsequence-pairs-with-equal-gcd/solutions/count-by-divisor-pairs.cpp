#include <vector>
#include <numeric>
#include <algorithm>
using namespace std;

class Solution {
public:
    int subsequencePairCount(vector<int>& nums) {
        const long long MOD = 1000000007LL;
        int n = nums.size();
        int top = *max_element(nums.begin(), nums.end());
        vector<long long> freq(top + 1, 0);
        for (int x : nums) freq[x]++;
        vector<long long> multiples(top + 1, 0);
        for (int d = 1; d <= top; d++)
            for (int m = d; m <= top; m += d) multiples[d] += freq[m];
        vector<long long> pow2(n + 1, 1), pow3(n + 1, 1);
        for (int i = 1; i <= n; i++) {
            pow2[i] = pow2[i - 1] * 2 % MOD;
            pow3[i] = pow3[i - 1] * 3 % MOD;
        }
        // Mobius values up to top, from the divisor-sum identity.
        vector<int> mu(top + 1, 0);
        mu[1] = 1;
        for (int i = 1; i <= top; i++)
            for (int j = 2 * i; j <= top; j += i) mu[j] -= mu[i];

        auto pairs = [&](int a, int b) -> long long {
            long long ca = multiples[a], cb = multiples[b];
            long long l = (long long)a / std::gcd(a, b) * b;
            long long both = l <= top ? multiples[l] : 0;
            long long ways = pow3[both] * pow2[ca - both] % MOD * pow2[cb - both] % MOD;
            long long r = (ways - pow2[ca] - pow2[cb] + 1) % MOD;
            return (r + MOD) % MOD;
        };

        long long total = 0;
        for (int g = 1; g <= top; g++) {
            int lim = top / g;
            for (int k = 1; k <= lim; k++) {
                if (mu[k] == 0) continue;
                for (int l = 1; l <= lim; l++) {
                    if (mu[l] == 0) continue;
                    int a = g * k, b = g * l;
                    int sign = mu[k] * mu[l];
                    long long part = pairs(a, b);
                    total = ((total + sign * part) % MOD + MOD) % MOD;
                }
            }
        }
        return (int)total;
    }
};
