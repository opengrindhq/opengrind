#include <vector>
using namespace std;

class Solution {
public:
    int numberOfSequence(int n, vector<int>& sick) {
        const long long MOD = 1000000007LL;
        int total = n - (int)sick.size();
        vector<long long> fact(total + 1, 1), pow2(n + 1, 1);
        for (int i = 1; i <= total; i++) fact[i] = fact[i - 1] * i % MOD;
        for (int i = 1; i <= n; i++) pow2[i] = pow2[i - 1] * 2 % MOD;
        // Modular inverse of fact[total] by repeated squaring; the others follow from it.
        long long inv = 1, base = fact[total], e = MOD - 2;
        while (e > 0) {
            if (e & 1) inv = inv * base % MOD;
            base = base * base % MOD;
            e >>= 1;
        }
        vector<long long> invFact(total + 1);
        invFact[total] = inv;
        for (int i = total; i >= 1; i--) invFact[i - 1] = invFact[i] * i % MOD;
        // Groups: before the first sick person, after the last, and between each neighbouring pair.
        vector<int> groups;
        groups.push_back(sick[0]);
        groups.push_back(n - 1 - sick.back());
        for (size_t i = 0; i + 1 < sick.size(); i++) groups.push_back(sick[i + 1] - sick[i] - 1);
        long long ans = fact[total];
        for (int g : groups) ans = ans * invFact[g] % MOD;
        // A group with sick people on both sides: two choices per member after the first.
        for (size_t i = 0; i + 1 < sick.size(); i++) {
            int gap = sick[i + 1] - sick[i] - 1;
            if (gap > 0) ans = ans * pow2[gap - 1] % MOD;
        }
        return (int)ans;
    }
};
