#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
    // The least total from the cell in row r that holds value, down to the bottom row.
    int cheapestFrom(int r, int value, const vector<vector<int>>& grid, const vector<vector<int>>& moveCost) {
        int m = grid.size(), n = grid[0].size();
        if (r == m - 1) return value;
        int wayOn = INT_MAX;
        for (int j = 0; j < n; j++) {
            int price = moveCost[value][j];
            wayOn = min(wayOn, price + cheapestFrom(r + 1, grid[r + 1][j], grid, moveCost));
        }
        int total = value + wayOn;
        return total;
    }

public:
    int minPathCost(vector<vector<int>>& grid, vector<vector<int>>& moveCost) {
        int answer = INT_MAX;
        for (int value : grid[0]) answer = min(answer, cheapestFrom(0, value, grid, moveCost));
        return answer;
    }
};
