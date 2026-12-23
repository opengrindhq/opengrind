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
        for (int r = 0; r < rows; ++r) {
            for (int c = 0; c < cols; ++c) {
                heights[c] = matrix[r][c] == '1' ? heights[c] + 1 : 0;
            }
            vector<int> stack;  // columns still open; their heights rise from bottom to top
            for (int i = 0; i <= cols; ++i) {
                int h = i < cols ? heights[i] : 0;  // past the last column, 0 closes the rest
                while (!stack.empty() && heights[stack.back()] >= h) {
                    int col = stack.back();
                    stack.pop_back();
                    int height = heights[col];
                    int left = stack.empty() ? 0 : stack.back() + 1;
                    int right = i - 1;
                    int width = right - left + 1;
                    int area = height * width;
                    best = max(best, area);
                }
                stack.push_back(i);
            }
        }
        return best;
    }
};
