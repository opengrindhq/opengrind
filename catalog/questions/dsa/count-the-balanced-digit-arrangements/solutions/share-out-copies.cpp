#include <algorithm>
#include <functional>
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
        vector<int> toEven(kinds.size(), 0);  // copies of each digit sent to the even indices
        vector<int> toOdd(kinds.size(), 0);   // the copies left for the odd indices

        function<long long(int, int, int)> share = [&](int at, int filled, int evenSum) -> long long {
            if (at == (int)kinds.size()) {
                if (filled != evenSlots || evenSum != half) return 0;
                long long evenOrders = fact[evenSlots], oddOrders = fact[oddSlots];
                for (size_t k = 0; k < kinds.size(); k++) {
                    evenOrders = evenOrders * inv[toEven[k]] % MOD;
                    oddOrders = oddOrders * inv[toOdd[k]] % MOD;
                }
                return evenOrders * oddOrders % MOD;
            }
            int d = kinds[at];
            long long count = 0;
            for (int e = 0; e <= min(cnt[d], evenSlots - filled); e++) {
                if (evenSum + d * e > half) break;
                toEven[at] = e;
                toOdd[at] = cnt[d] - e;
                count = (count + share(at + 1, filled + e, evenSum + d * e)) % MOD;
            }
            return count;
        };
        return (int)share(0, 0, 0);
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
