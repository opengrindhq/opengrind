#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int largestSubmatrix(vector<vector<int>>& matrix) {
        int rows = matrix.size();
        int cols = matrix[0].size();
        vector<int> heights(cols, 0);  // how many 1s stand in each column, straight up from the current row
        int best = 0;
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                heights[c] = matrix[r][c] == 1 ? heights[c] + 1 : 0;
            }
            vector<int> tallest = heights;  // a copy, so each height stays with its column
            sort(tallest.begin(), tallest.end(), greater<int>());
            for (int width = 1; width <= cols; width++) {
                int height = tallest[width - 1];  // the shortest of the first `width` columns
                int area = height * width;
                best = max(best, area);
            }
        }
        return best;
    }
};
