#include <vector>
using namespace std;

class Solution {
public:
    int minPaintCost(vector<vector<int>>& costs) {
        int k = costs[0].size();
        // The house before: its cheapest total, that total's color, and the cheapest total in any other color.
        int low = 0, lowColor = -1, second = 0;
        for (const vector<int>& row : costs) {
            vector<int> totals(k);
            for (int color = 0; color < k; color++)
                totals[color] = row[color] + (color == lowColor ? second : low);
            lowColor = 0;
            for (int color = 1; color < k; color++)
                if (totals[color] < totals[lowColor]) lowColor = color;
            low = totals[lowColor];
            int secondColor = lowColor == 0 ? 1 : 0;
            for (int color = 0; color < k; color++)
                if (color != lowColor && totals[color] < totals[secondColor]) secondColor = color;
            second = totals[secondColor];
        }
        return low;
    }
};
