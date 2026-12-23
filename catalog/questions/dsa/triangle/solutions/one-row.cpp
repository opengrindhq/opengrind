#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumTotal(vector<vector<int>>& triangle) {
        vector<int> best = triangle.back();  // the bottom row: each number is its own total
        for (int r = (int)triangle.size() - 2; r >= 0; r--) {
            for (int j = 0; j <= r; j++) {
                int number = triangle[r][j];
                int below = best[j];  // not yet written this pass: the total straight below
                int right = best[j + 1];  // not yet written either: the total below and to the right
                int smaller = min(below, right);
                best[j] = number + smaller;
            }
        }
        return best[0];
    }
};
