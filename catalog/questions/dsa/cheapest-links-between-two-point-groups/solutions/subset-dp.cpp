#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int connectTwoGroups(vector<vector<int>>& cost) {
        int cols = cost[0].size();
        int size = 1 << cols;
        const int INF = 1000000000;
        vector<int> best(size, INF);
        best[0] = 0;
        for (const auto& row : cost) {
            int cheapest = *min_element(row.begin(), row.end());
            vector<int> linked(size, INF);
            for (int j = 0; j < cols; j++) {
                int bit = 1 << j;
                for (int mask = 0; mask < size; mask++) {
                    if (mask & bit) continue;
                    int start = min(best[mask], linked[mask]);
                    if (start >= INF) continue;
                    if (start + row[j] < linked[mask | bit]) linked[mask | bit] = start + row[j];
                }
            }
            for (int mask = 0; mask < size; mask++) {
                best[mask] = min(best[mask] + cheapest, linked[mask]);
            }
        }
        return best[size - 1];
    }
};
