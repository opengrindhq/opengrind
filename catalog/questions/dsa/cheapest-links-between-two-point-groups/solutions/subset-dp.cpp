#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int connectTwoGroups(vector<vector<int>>& cost) {
        int cols = cost[0].size();
        int size = 1 << cols;
        const int INF = 1000000000;
        // best[mask]: least total so far, with every second-group point in mask linked (others may be too)
        vector<int> best(size, INF);
        best[0] = 0;
        for (const auto& row : cost) {
            // linked[mask]: the same, once this first-group point has a link of its own
            vector<int> linked(size, INF);
            for (int j = 0; j < cols; j++) {
                for (int mask = 0; mask < size; mask++) {
                    int start = min(best[mask], linked[mask]);
                    if ((mask >> j & 1) || start == INF) continue;
                    int into = mask | 1 << j;
                    int total = start + row[j];
                    linked[into] = min(linked[into], total);
                }
            }
            // a point that adds no new link to the mask still pays for its cheapest link
            int price = *min_element(row.begin(), row.end());
            for (int mask = 0; mask < size; mask++) {
                if (best[mask] == INF) continue;
                linked[mask] = min(linked[mask], best[mask] + price);
            }
            best = linked;
        }
        return best[size - 1];
    }
};
