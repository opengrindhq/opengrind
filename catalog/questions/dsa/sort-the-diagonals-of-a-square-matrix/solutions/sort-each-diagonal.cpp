#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> sortMatrix(vector<vector<int>>& grid) {
        int n = grid.size();
        vector<vector<int>> result = grid;
        // Diagonal d holds the cells where column minus row is d.
        for (int d = -(n - 1); d < n; d++) {
            int r0 = max(0, -d), c0 = max(0, d);
            vector<int> values;
            for (int r = r0, c = c0; r < n && c < n; r++, c++) values.push_back(grid[r][c]);
            sort(values.begin(), values.end());
            // On or below the main diagonal the values do not increase; above it they do not decrease.
            if (d <= 0) reverse(values.begin(), values.end());
            int k = 0;
            for (int r = r0, c = c0; r < n && c < n; r++, c++) result[r][c] = values[k++];
        }
        return result;
    }
};
