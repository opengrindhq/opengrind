#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> findOccurrences(vector<vector<int>>& matrix, int target) {
        vector<vector<int>> result;
        for (int r = 0; r < (int)matrix.size(); r++) {
            for (int c = 0; c < (int)matrix[r].size(); c++) {
                if (matrix[r][c] == target) {
                    result.push_back({r, c});
                }
            }
        }
        return result;
    }
};
