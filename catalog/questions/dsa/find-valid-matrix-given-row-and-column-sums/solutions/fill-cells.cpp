#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> restoreMatrix(vector<int>& rowSum, vector<int>& colSum) {
        vector<int> rows = rowSum;  // what each row still needs
        vector<int> cols = colSum;  // what each column still needs
        vector<vector<int>> grid(rows.size(), vector<int>(cols.size(), 0));
        for (size_t i = 0; i < rows.size(); i++) {
            for (size_t j = 0; j < cols.size(); j++) {
                int rowNeeds = rows[i];
                int colNeeds = cols[j];
                int put = min(rowNeeds, colNeeds);
                grid[i][j] = put;
                rows[i] -= put;
                cols[j] -= put;
            }
        }
        return grid;
    }
};
