#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int findMaxValueOfEquation(vector<vector<int>>& points, int k) {
        int best = 0;
        bool found = false;
        vector<int> early;  // early[i] = y - x: what point i adds as the earlier point of a pair
        priority_queue<pair<int, int>> heap;  // (early score, index), the highest early score on top
        for (int j = 0; j < (int)points.size(); j++) {
            int xj = points[j][0], yj = points[j][1];
            early.push_back(yj - xj);
            int late = yj + xj;  // what point j adds as the later point of a pair
            // Drop the top while it is too far away. x only grows, so it never comes back in reach.
            while (!heap.empty() && xj - points[heap.top().second][0] > k) heap.pop();
            if (!heap.empty()) {
                int i = heap.top().second;
                int value = early[i] + late;
                if (!found || value > best) best = value;
                found = true;
            }
            heap.push({early[j], j});
        }
        return best;
    }
};
