#include <algorithm>
#include <numeric>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    long long findKthSmallest(vector<int>& coins, int k) {
        // Each subset of coins gives its lowest common multiple, signed by inclusion-exclusion.
        vector<pair<long long, long long>> terms;
        for (int coin : coins) {
            size_t n = terms.size();
            terms.push_back({coin, 1});
            for (size_t i = 0; i < n; i++) {
                long long t = terms[i].first;
                terms.push_back({t / gcd(t, (long long)coin) * coin, -terms[i].second});
            }
        }
        long long high = (long long)*min_element(coins.begin(), coins.end()) * k;
        vector<pair<long long, long long>> live;
        for (auto& term : terms)
            if (term.first <= high) live.push_back(term);
        auto count = [&](long long limit) {
            long long total = 0;
            for (auto& term : live) total += term.second * (limit / term.first);
            return total;
        };
        long long low = 1;
        while (low < high) {
            long long mid = low + (high - low) / 2;
            if (count(mid) >= k) high = mid;
            else low = mid + 1;
        }
        return low;
    }
};
