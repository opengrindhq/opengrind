#include <vector>
using namespace std;

class Solution {
public:
    int numSubmat(vector<vector<int>>& mat) {
        int width = mat[0].size();
        vector<int> heights(width, 0);
        int total = 0;
        for (auto& row : mat) {
            for (int col = 0; col < width; col++) heights[col] = row[col] ? heights[col] + 1 : 0;
            // ways[j]: all-ones rectangles with their bottom edge on this row and their right edge at column j.
            vector<int> ways(width, 0);
            vector<int> stack;
            for (int j = 0; j < width; j++) {
                int height = heights[j];
                while (!stack.empty() && heights[stack.back()] >= height) stack.pop_back();
                int prev = stack.empty() ? -1 : stack.back();  // the nearest shorter column on the left
                int carried = prev >= 0 ? ways[prev] : 0;  // rectangles that reach back over prev
                int wide = j - prev;
                int fresh = height * wide;  // rectangles that start after prev
                ways[j] = carried + fresh;
                stack.push_back(j);
                total += ways[j];
            }
        }
        return total;
    }
};
