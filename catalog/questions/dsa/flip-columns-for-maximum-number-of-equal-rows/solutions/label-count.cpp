#include <algorithm>
#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int maxEqualRowsAfterFlips(vector<vector<int>>& matrix) {
        unordered_map<string, int> counts;
        int best = 0;
        for (const vector<int>& row : matrix) {
            // A '1' in the label marks a column to flip so that every cell of this row equals its first cell.
            string label;
            for (int cell : row) label += (cell ^ row[0]) ? '1' : '0';
            best = max(best, ++counts[label]);
        }
        return best;
    }
};
