#include <algorithm>
#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    int shoppingOffers(vector<int>& price, vector<vector<int>>& special, vector<int>& needs) {
        map<vector<int>, int> cache;
        return cheapest(price, special, needs, cache);
    }

private:
    int cheapest(vector<int>& price, vector<vector<int>>& special, vector<int>& left, map<vector<int>, int>& cache) {
        auto known = cache.find(left);
        if (known != cache.end()) return known->second;
        int n = price.size();
        int best = 0;
        for (int i = 0; i < n; i++) best += price[i] * left[i];
        for (auto& offer : special) {
            bool fits = true;
            for (int i = 0; i < n; i++) {
                if (left[i] < offer[i]) { fits = false; break; }
            }
            if (!fits) continue;
            vector<int> rest(n);
            for (int i = 0; i < n; i++) rest[i] = left[i] - offer[i];
            best = min(best, offer[n] + cheapest(price, special, rest, cache));
        }
        cache[left] = best;
        return best;
    }
};
