#include <vector>
using namespace std;

class Solution {
public:
    int countSubmatrices(vector<vector<int>>& grid, int k) {
        int width = (int)grid[0].size();
        // columnSums[c] holds the total of the rectangle from the top-left cell down to the current row, out to column c.
        vector<int> columnSums(width, 0);
        int count = 0;
        for (auto& row : grid) {
            int running = 0;
            for (int c = 0; c < width; c++) {
                running += row[c];
                columnSums[c] += running;
                if (columnSums[c] <= k) {
                    count++;
                }
            }
        }
        return count;
    }
};
