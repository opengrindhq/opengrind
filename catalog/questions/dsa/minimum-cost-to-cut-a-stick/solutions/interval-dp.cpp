#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int minCost(int n, vector<int>& cuts) {
        vector<int> points(cuts);
        points.push_back(0);
        points.push_back(n);
        sort(points.begin(), points.end());
        int m = points.size();
        // cost[i][j]: least cost of making every cut strictly between points i and j
        vector<vector<int>> cost(m, vector<int>(m, 0));
        for (int gap = 2; gap < m; gap++) {
            for (int i = 0; i + gap < m; i++) {
                int j = i + gap;
                int piece = points[j] - points[i];
                int cheapest = INT_MAX;
                for (int k = i + 1; k < j; k++) {  // the cut made first in this piece
                    int left = cost[i][k];
                    int right = cost[k][j];
                    int total = piece + left + right;
                    if (total < cheapest) {
                        cheapest = total;
                    }
                }
                cost[i][j] = cheapest;
            }
        }
        return cost[0][m - 1];
    }
};
