#include <vector>
using namespace std;

class Solution {
public:
    int countSubmatrices(vector<vector<int>>& grid, int k) {
        int width = (int)grid[0].size();
        // columnSums[c] holds the total of the rectangle from the top-left cell down to the last row read, out to column c.
        vector<int> columnSums(width, 0);
        int count = 0;
        for (int r = 0; r < (int)grid.size(); r++) {
            int running = 0;  // the sum of row r so far
            for (int c = 0; c < width; c++) {
                running += grid[r][c];
                int above = columnSums[c];
                int total = above + running;
                columnSums[c] = total;
                if (total <= k) {
                    count++;
                }
            }
        }
        return count;
    }
};
