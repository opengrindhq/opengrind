#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int minPaintCost(vector<vector<int>>& costs) {
        int k = costs[0].size();
        vector<int> totals(k, 0);  // the least total so far, for each color of the last house painted
        for (const vector<int>& row : costs) {
            vector<int> newTotals(k);
            for (int color = 0; color < k; color++) {
                // Each color looks at every other color of the house before.
                int smallest = INT_MAX;
                for (int other = 0; other < k; other++)
                    if (other != color) smallest = min(smallest, totals[other]);
                int total = row[color] + smallest;
                newTotals[color] = total;
            }
            totals = newTotals;
        }
        int cheapest = *min_element(totals.begin(), totals.end());
        return cheapest;
    }
};
