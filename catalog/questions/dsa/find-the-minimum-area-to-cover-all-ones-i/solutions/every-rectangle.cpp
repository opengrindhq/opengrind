#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumArea(vector<vector<int>>& grid) {
        int m = grid.size(), n = grid[0].size();
        int total = 0;
        for (auto& row : grid) total += count(row.begin(), row.end(), 1);
        int best = m * n;  // the whole grid always holds every 1
        for (int top = 0; top < m; top++) {
            for (int bottom = top; bottom < m; bottom++) {
                for (int left = 0; left < n; left++) {
                    for (int right = left; right < n; right++) {
                        int height = bottom - top + 1;
                        int width = right - left + 1;
                        int area = height * width;
                        int inside = 0;
                        for (int i = top; i <= bottom; i++) {
                            for (int j = left; j <= right; j++) {
                                if (grid[i][j] == 1) inside++;
                            }
                        }
                        if (inside == total) best = min(best, area);
                    }
                }
            }
        }
        return best;
    }
};
