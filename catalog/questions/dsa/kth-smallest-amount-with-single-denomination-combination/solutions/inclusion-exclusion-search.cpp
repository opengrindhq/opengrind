#include <algorithm>
#include <numeric>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    long long findKthSmallest(vector<int>& coins, int k) {
        // One term for each group of coins: its least common multiple, and whether it is added or taken away.
        vector<pair<long long, long long>> terms;
        for (int coin : coins) {
            size_t known = terms.size();
            terms.push_back({coin, 1});
            for (size_t i = 0; i < known; i++) {
                auto [lcm, sign] = terms[i];
                terms.push_back({lcm / gcd(lcm, (long long)coin) * coin, -sign});  // one coin more flips the sign
            }
        }

        // The smallest coin alone makes k amounts by high. A larger multiple never fits.
        long long low = 1, high = (long long)*min_element(coins.begin(), coins.end()) * k;
        vector<pair<long long, long long>> live;
        for (auto& term : terms)
            if (term.first <= high) live.push_back(term);

        auto count = [&](long long limit) {
            long long total = 0;
            for (auto& [lcm, sign] : live) total += sign * (limit / lcm);
            return total;
        };

        while (low < high) {
            long long mid = low + (high - low) / 2;
            long long reached = count(mid);
            if (reached >= k) high = mid;
            else low = mid + 1;
        }
        return low;
    }
};
