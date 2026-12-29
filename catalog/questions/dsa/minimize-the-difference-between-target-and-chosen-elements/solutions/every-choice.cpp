#include <algorithm>
#include <climits>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
    // The smallest gap we can end with, when rows before r are used and add up to `total`.
    int pick(const vector<vector<int>>& mat, int target, int r, int total) {
        if (r == (int)mat.size()) {
            int gap = abs(target - total);
            return gap;
        }
        int best = INT_MAX;
        for (int value : mat[r]) {
            best = min(best, pick(mat, target, r + 1, total + value));
        }
        return best;
    }

public:
    int minimizeTheDifference(vector<vector<int>>& mat, int target) {
        return pick(mat, target, 0, 0);
    }
};
