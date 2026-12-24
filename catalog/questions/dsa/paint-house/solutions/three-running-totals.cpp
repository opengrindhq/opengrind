#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minPaintCost(vector<vector<int>>& costs) {
        // The least total so far with the current house in each colour.
        int red = costs[0][0], blue = costs[0][1], green = costs[0][2];
        for (size_t i = 1; i < costs.size(); i++) {
            // Work out all three before replacing any: each one reads the old totals.
            int smaller = min(blue, green);
            int newRed = costs[i][0] + smaller;
            smaller = min(red, green);
            int newBlue = costs[i][1] + smaller;
            smaller = min(red, blue);
            int newGreen = costs[i][2] + smaller;
            red = newRed;
            blue = newBlue;
            green = newGreen;
        }
        int cheapest = min(red, min(blue, green));
        return cheapest;
    }
};
