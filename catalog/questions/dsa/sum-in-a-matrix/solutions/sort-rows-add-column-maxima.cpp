#include <algorithm>
#include <functional>
#include <vector>
using namespace std;

class Solution {
public:
    int matrixSum(vector<vector<int>>& nums) {
        vector<vector<int>> rows = nums;
        size_t width = 0;
        for (size_t r = 0; r < rows.size(); r++) {
            sort(rows[r].begin(), rows[r].end(), greater<int>());
            width = max(width, rows[r].size());
        }
        int score = 0;
        for (size_t j = 0; j < width; j++) {
            int best = 0;
            for (size_t r = 0; r < rows.size(); r++) {
                if (j < rows[r].size()) {
                    best = max(best, rows[r][j]);
                }
            }
            score += best;
        }
        return score;
    }
};
