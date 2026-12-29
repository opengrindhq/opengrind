#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int minPathCost(vector<vector<int>>& grid, vector<vector<int>>& moveCost) {
        int m = grid.size(), n = grid[0].size();
        vector<int> cost = grid[0];  // a walk that stops in the top row is just that cell
        for (int r = 1; r < m; r++) {
            vector<int> above = cost;  // the least total of a walk down to each cell of the row above
            for (int j = 0; j < n; j++) {
                int cheapest = INT_MAX;
                for (int i = 0; i < n; i++) {
                    int value = grid[r - 1][i];
                    int price = moveCost[value][j];  // set by the value left and the column landed in
                    int wayIn = above[i] + price;
                    cheapest = min(cheapest, wayIn);
                }
                cost[j] = cheapest + grid[r][j];
            }
        }
        int answer = *min_element(cost.begin(), cost.end());
        return answer;
    }
};
