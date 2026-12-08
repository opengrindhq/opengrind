#include <vector>
using namespace std;

class Solution {
public:
    int numSubmat(vector<vector<int>>& mat) {
        int width = mat[0].size();
        vector<int> heights(width, 0);
        int total = 0;
        for (auto& row : mat) {
            for (int j = 0; j < width; j++) heights[j] = row[j] ? heights[j] + 1 : 0;
            vector<int> ways(width, 0);
            vector<int> stack;
            for (int j = 0; j < width; j++) {
                while (!stack.empty() && heights[stack.back()] >= heights[j]) stack.pop_back();
                int prev = stack.empty() ? -1 : stack.back();
                ways[j] = (prev >= 0 ? ways[prev] : 0) + heights[j] * (j - prev);
                stack.push_back(j);
                total += ways[j];
            }
        }
        return total;
    }
};
