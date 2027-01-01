#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumArea(vector<vector<int>>& grid) {
        int top = INT_MAX, bottom = -1, left = INT_MAX, right = -1;
        int area = 0;
        for (int i = 0; i < (int)grid.size(); i++) {
            for (int j = 0; j < (int)grid[i].size(); j++) {
                if (grid[i][j] == 1) {
                    top = min(top, i);
                    bottom = max(bottom, i);
                    left = min(left, j);
                    right = max(right, j);
                    int height = bottom - top + 1;
                    int width = right - left + 1;
                    area = height * width; // the smallest rectangle around the ones so far
                }
            }
        }
        return area;
    }
};
