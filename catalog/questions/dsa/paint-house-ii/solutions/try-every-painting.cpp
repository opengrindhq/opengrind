#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
    // The least cost of this house and every one after it, when the house before has color `before`.
    int cheapestFrom(const vector<vector<int>>& costs, int house, int before) {
        int k = costs[0].size();
        int last = (int)costs.size() - 1;
        int best = INT_MAX;
        if (house == last) {
            for (int color = 0; color < k; color++)
                if (color != before) best = min(best, costs[house][color]);
            return best;
        }
        for (int color = 0; color < k; color++) {
            if (color == before) continue;
            int rest = cheapestFrom(costs, house + 1, color);
            int total = costs[house][color] + rest;
            best = min(best, total);
        }
        return best;
    }

public:
    int minPaintCost(vector<vector<int>>& costs) {
        int answer = cheapestFrom(costs, 0, -1);  // nothing stands before the first house
        return answer;
    }
};
