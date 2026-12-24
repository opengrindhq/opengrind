#include <algorithm>
#include <climits>
#include <string>
#include <vector>
using namespace std;

class Solution {
    const vector<string> COLOURS = {"red", "blue", "green"};

    // The least cost of this house and every one after it, when the house before has colour `before`.
    int cheapestFrom(const vector<vector<int>>& costs, int house, int before) {
        int last = (int)costs.size() - 1;
        int best = INT_MAX;
        for (int colour = 0; colour < 3; colour++) {
            if (colour == before) continue;
            string choice = COLOURS[colour];  // only for reading along
            int cost = costs[house][colour];
            int rest = house < last ? cheapestFrom(costs, house + 1, colour) : 0;
            best = min(best, cost + rest);
        }
        return best;
    }

public:
    int minPaintCost(vector<vector<int>>& costs) {
        int answer = cheapestFrom(costs, 0, -1);  // nothing stands before the first house
        return answer;
    }
};
