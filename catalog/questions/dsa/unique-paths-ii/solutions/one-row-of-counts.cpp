#include <vector>
using namespace std;

class Solution {
public:
    int uniquePathsWithObstacles(vector<vector<int>>& obstacleGrid) {
        int cols = (int)obstacleGrid[0].size();
        vector<unsigned long long> ways(cols, 0);
        for (int row = 0; row < (int)obstacleGrid.size(); row++) {
            for (int col = 0; col < cols; col++) {
                if (obstacleGrid[row][col] == 1) ways[col] = 0;
                else if (row == 0 && col == 0) ways[col] = 1;
                else if (col > 0) ways[col] += ways[col - 1];
            }
        }
        return (int)ways[cols - 1];
    }
};
