#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minPaintCost(vector<vector<int>>& costs) {
        int red = costs[0][0], blue = costs[0][1], green = costs[0][2];
        for (size_t i = 1; i < costs.size(); i++) {
            int r = costs[i][0] + min(blue, green);
            int b = costs[i][1] + min(red, green);
            int g = costs[i][2] + min(red, blue);
            red = r;
            blue = b;
            green = g;
        }
        return min(red, min(blue, green));
    }
};
