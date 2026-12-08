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
        for (int length = 2; length < m; length++)
            for (int i = 0; i + length < m; i++) {
                int j = i + length;
                int cheapestInner = INT_MAX;
                for (int k = i + 1; k < j; k++)
                    cheapestInner = min(cheapestInner, cost[i][k] + cost[k][j]);
                cost[i][j] = cheapestInner + points[j] - points[i];
            }
        return cost[0][m - 1];
    }
};
