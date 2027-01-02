#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int minMoves(vector<int>& a) {
        const int unreachable = 1000000000;
        auto options = [](int x) {
            return vector<pair<int, int>>{{-x, 1}, {0, 0}, {x, 1}};
        };
        // Each pair is a value the latest index can end on, with the fewest moves that get there.
        vector<pair<int, int>> prev = options(a[0]);
        for (size_t i = 1; i < a.size(); i++) {
            vector<pair<int, int>> cur;
            for (auto [value, cost] : options(a[i])) {
                int cheapest = unreachable;
                for (auto [end, spent] : prev) {
                    if (end < value && spent < cheapest) cheapest = spent;
                }
                int moves = cheapest + cost;
                if (moves < unreachable) cur.push_back({value, moves});
            }
            if (cur.empty()) return -1;
            prev = cur;
        }
        int fewest = unreachable;
        for (auto [end, spent] : prev) fewest = min(fewest, spent);
        return fewest;
    }
};
