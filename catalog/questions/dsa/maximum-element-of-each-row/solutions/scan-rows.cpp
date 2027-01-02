#include <vector>
using namespace std;

class Solution {
public:
    vector<int> maxEachRow(vector<vector<int>>& grid) {
        vector<int> result;
        for (size_t i = 0; i < grid.size(); i++) {
            const vector<int>& row = grid[i];
            int best = row[0]; // a number from this row, never 0
            for (size_t j = 1; j < row.size(); j++) {
                int value = row[j];
                if (value > best) {
                    best = value;
                }
            }
            result.push_back(best);
        }
        return result;
    }
};
