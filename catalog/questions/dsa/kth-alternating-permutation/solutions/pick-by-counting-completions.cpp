#include <vector>
using namespace std;

class Solution {
public:
    vector<int> kthAlternatingPermutation(int n, long long k) {
        // Counts above this are capped; k never exceeds 10^15, so a capped count still compares correctly.
        const long long cap = 2000000000000000LL;
        auto mul = [&](long long a, long long b) -> long long {
            if (a == 0 || b == 0) return 0;
            if (a > cap / b) return cap;
            return min(cap, a * b);
        };
        vector<long long> fact(n + 1, 1);
        for (int i = 1; i <= n; i++) fact[i] = mul(fact[i - 1], i);
        auto arrangements = [&](int odds, int evens, bool startOdd) -> long long {
            int length = odds + evens;
            if (length == 0) return 1;
            int first = startOdd ? odds : evens;
            int second = startOdd ? evens : odds;
            if (first != (length + 1) / 2 || second != length / 2) return 0;
            return mul(fact[odds], fact[evens]);
        };

        int oddsLeft = (n + 1) / 2, evensLeft = n / 2;
        long long total = min(cap, arrangements(oddsLeft, evensLeft, true) + arrangements(oddsLeft, evensLeft, false));
        if (k > total) return {};

        vector<int> remaining;
        for (int x = 1; x <= n; x++) remaining.push_back(x);
        vector<int> result;
        int previous = -1;
        for (int position = 0; position < n; position++) {
            for (size_t idx = 0; idx < remaining.size(); idx++) {
                int x = remaining[idx];
                int parity = x % 2;
                if (parity == previous) continue;
                // Put x here: these numbers are left, and the next one must have the other parity.
                int oddsAfter = oddsLeft - parity, evensAfter = evensLeft - (1 - parity);
                long long count = arrangements(oddsAfter, evensAfter, parity == 0); // ways to finish after x
                if (k <= count) {
                    result.push_back(x);
                    remaining.erase(remaining.begin() + idx);
                    previous = parity;
                    if (parity) {
                        oddsLeft--;
                    } else {
                        evensLeft--;
                    }
                    break;
                }
                k -= count; // pass every permutation that has x here
            }
        }
        return result;
    }
};
