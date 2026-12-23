#include <vector>
using namespace std;

class Solution {
public:
    int uniquePathsWithObstacles(vector<vector<int>>& obstacleGrid) {
        int rows = (int)obstacleGrid.size(), cols = (int)obstacleGrid[0].size();
        // Unsigned: a cell with no way on to the finish may hold a count too large for any integer, and must wrap safely.
        vector<unsigned long long> ways(cols, 0);
        for (int row = 0; row < rows; row++) {
            for (int col = 0; col < cols; col++) {
                unsigned long long above = ways[col];  // not yet written this pass: still the row above's count
                if (obstacleGrid[row][col] == 1) {
                    ways[col] = 0;  // blocked: wipe the count from above
                } else if (row == 0 && col == 0) {
                    ways[col] = 1;  // the start: the robot is already here
                } else if (col > 0) {
                    unsigned long long left = ways[col - 1];  // already written this pass: this row's count
                    ways[col] = above + left;
                }
            }
        }
        return (int)ways[cols - 1];
    }
};
