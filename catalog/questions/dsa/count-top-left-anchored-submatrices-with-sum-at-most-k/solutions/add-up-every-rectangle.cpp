#include <vector>
using namespace std;

class Solution {
public:
    int countSubmatrices(vector<vector<int>>& grid, int k) {
        int count = 0;
        for (int bottom = 0; bottom < (int)grid.size(); bottom++) {
            for (int right = 0; right < (int)grid[0].size(); right++) {
                // Add up the rectangle that ends at row bottom, column right.
                int total = 0;
                for (int r = 0; r <= bottom; r++) {
                    for (int c = 0; c <= right; c++) {
                        total += grid[r][c];
                    }
                }
                if (total <= k) {
                    count++;
                }
            }
        }
        return count;
    }
};
