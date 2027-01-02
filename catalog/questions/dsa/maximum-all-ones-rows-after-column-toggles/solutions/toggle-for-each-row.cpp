#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxFullRows(vector<vector<int>>& matrix, int k) {
        int best = 0;
        for (const auto& row : matrix) {
            // To fill this row, toggle each column where it holds a 0.
            vector<int> columns;
            for (int c = 0; c < (int)row.size(); c++) {
                if (row[c] == 0) columns.push_back(c);
            }
            vector<vector<int>> after = matrix;
            int full = 0;
            for (auto& other : after) {
                for (int c : columns) other[c] = 1 - other[c];
                if (count(other.begin(), other.end(), 0) == 0) full++;
            }
            int leftover = k - (int)columns.size();
            int odd = leftover % 2;
            // Spare toggles cancel only in pairs, two on the same column.
            if (leftover >= 0 && odd == 0) {
                best = max(best, full);
            }
        }
        return best;
    }
};
