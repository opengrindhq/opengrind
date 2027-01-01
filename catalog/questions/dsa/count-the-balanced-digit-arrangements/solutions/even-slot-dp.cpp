#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int countBalancedPermutations(string num) {
        const long long MOD = 1000000007LL;
        int cnt[10] = {0};
        for (char ch : num) cnt[ch - '0']++;
        int total = 0;
        for (int d = 0; d < 10; d++) total += d * cnt[d];
        if (total % 2) return 0;
        int half = total / 2;
        int length = num.size();
        int evenSlots = (length + 1) / 2, oddSlots = length / 2;

        vector<long long> fact(length + 1, 1), inv(length + 1, 1);
        for (int i = 1; i <= length; i++) fact[i] = fact[i - 1] * i % MOD;
        for (int i = 0; i <= length; i++) inv[i] = powmod(fact[i], MOD - 2, MOD);

        vector<int> kinds;
        for (int d = 0; d < 10; d++) if (cnt[d] > 0) kinds.push_back(d);

        // ways[j][s]: weight of choosing j digits for even indices with sum s, over the digit values so far.
        vector<vector<long long>> ways(evenSlots + 1, vector<long long>(half + 1, 0));
        ways[0][0] = 1;
        for (int d : kinds) {
            vector<vector<long long>> nxt(evenSlots + 1, vector<long long>(half + 1, 0));
            for (int j = 0; j <= evenSlots; j++) {
                for (int s = 0; s <= half; s++) {
                    long long v = ways[j][s];
                    if (v == 0) continue;
                    for (int e = 0; e <= min(cnt[d], evenSlots - j); e++) {
                        if (s + d * e > half) break;
                        long long w = v * inv[e] % MOD * inv[cnt[d] - e] % MOD;
                        nxt[j + e][s + d * e] = (nxt[j + e][s + d * e] + w) % MOD;
                    }
                }
            }
            ways = nxt;
        }
        return (int)(ways[evenSlots][half] * fact[evenSlots] % MOD * fact[oddSlots] % MOD);
    }

private:
    static long long powmod(long long b, long long e, long long m) {
        long long r = 1;
        b %= m;
        while (e > 0) {
            if (e & 1) r = r * b % m;
            b = b * b % m;
            e >>= 1;
        }
        return r;
    }
};
