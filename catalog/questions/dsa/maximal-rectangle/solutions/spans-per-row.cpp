#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maximalRectangle(vector<vector<char>>& matrix) {
        int rows = matrix.size();
        int cols = matrix[0].size();
        vector<int> heights(cols, 0);
        int best = 0;
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                heights[c] = matrix[r][c] == '1' ? heights[c] + 1 : 0;
            }
            for (int left = 0; left < cols; left++) {
                int low = heights[left];
                for (int right = left; right < cols; right++) {
                    low = min(low, heights[right]);  // the shortest column caps the run
                    int width = right - left + 1;
                    int area = low * width;
                    best = max(best, area);
                }
            }
        }
        return best;
    }
};
