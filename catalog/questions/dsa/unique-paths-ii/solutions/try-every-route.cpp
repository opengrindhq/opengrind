#include <string>
#include <vector>
using namespace std;

class Solution {
    int rows = 0, cols = 0;

    // How many routes run from this cell to the finish.
    int routes(vector<vector<int>>& obstacleGrid, int row, int col) {
        if (row == rows || col == cols || obstacleGrid[row][col] == 1) return 0;  // off the grid, or blocked
        if (row == rows - 1 && col == cols - 1) return 1;  // the finish: one route, which stops here
        string move = "down";
        int below = routes(obstacleGrid, row + 1, col);
        move = "right";
        int beside = routes(obstacleGrid, row, col + 1);
        return below + beside;
    }

public:
    int uniquePathsWithObstacles(vector<vector<int>>& obstacleGrid) {
        rows = (int)obstacleGrid.size();
        cols = (int)obstacleGrid[0].size();
        int answer = routes(obstacleGrid, 0, 0);  // the start's count is every route
        return answer;
    }
};
