#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int minMoves(vector<int>& a) {
        auto options = [](long long x) {
            return vector<pair<long long, int>>{{0, 0}, {-x, 1}, {x, 1}};
        };
        vector<pair<long long, int>> prev = options(a[0]);
        for (size_t i = 1; i < a.size(); i++) {
            vector<pair<long long, int>> cur;
            for (auto [value, cost] : options(a[i])) {
                int cheapest = -1;
                for (auto [pv, pc] : prev) {
                    if (pv < value && (cheapest < 0 || pc < cheapest)) cheapest = pc;
                }
                if (cheapest >= 0) cur.push_back({value, cheapest + cost});
            }
            if (cur.empty()) return -1;
            prev = cur;
        }
        int best = prev[0].second;
        for (auto [v, c] : prev) best = min(best, c);
        return best;
    }
};
