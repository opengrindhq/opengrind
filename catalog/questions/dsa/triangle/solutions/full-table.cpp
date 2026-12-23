#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumTotal(vector<vector<int>>& triangle) {
        // Each cell ends up holding the smallest total from its number down to the bottom row.
        vector<vector<int>> totals = triangle;
        for (int r = (int)triangle.size() - 2; r >= 0; r--) {
            for (int j = 0; j <= r; j++) {
                int number = triangle[r][j];
                int below = totals[r + 1][j];
                int right = totals[r + 1][j + 1];
                int smaller = min(below, right);
                totals[r][j] = number + smaller;
            }
        }
        return totals[0][0];
    }
};
