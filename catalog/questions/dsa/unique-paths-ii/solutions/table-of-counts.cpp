#include <vector>
using namespace std;

class Solution {
public:
    int uniquePathsWithObstacles(vector<vector<int>>& obstacleGrid) {
        int rows = (int)obstacleGrid.size(), cols = (int)obstacleGrid[0].size();
        // Unsigned: a cell with no way on to the finish may hold a count too large for any integer, and must wrap safely.
        vector<vector<unsigned long long>> ways(rows, vector<unsigned long long>(cols, 0));
        for (int row = 0; row < rows; row++) {
            for (int col = 0; col < cols; col++) {
                if (obstacleGrid[row][col] == 1) continue;  // blocked: no route may step here, so its count stays 0
                if (row == 0 && col == 0) {
                    ways[row][col] = 1;  // the start: the robot is already here
                    continue;
                }
                unsigned long long above = row > 0 ? ways[row - 1][col] : 0;  // routes whose last move is down
                unsigned long long left = col > 0 ? ways[row][col - 1] : 0;  // routes whose last move is right
                ways[row][col] = above + left;
            }
        }
        return (int)ways[rows - 1][cols - 1];
    }
};
