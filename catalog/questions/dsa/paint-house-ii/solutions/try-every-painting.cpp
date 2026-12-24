#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
    // The least cost of this house and every one after it, when the house before has color `before`.
    int cheapestFrom(const vector<vector<int>>& costs, int house, int before) {
        int k = costs[0].size();
        int last = (int)costs.size() - 1;
        int answer = INT_MAX;
        for (int color = 0; color < k; color++) {
            if (color == before) continue;
            int rest = house < last ? cheapestFrom(costs, house + 1, color) : 0;
            answer = min(answer, costs[house][color] + rest);
        }
        return answer;
    }

public:
    int minPaintCost(vector<vector<int>>& costs) {
        return cheapestFrom(costs, 0, -1);  // nothing stands before the first house
    }
};
