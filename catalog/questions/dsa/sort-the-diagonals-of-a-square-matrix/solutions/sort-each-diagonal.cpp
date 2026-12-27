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
            // It starts in the first column when d is negative, and in the first row otherwise.
            int row = max(0, -d), col = max(0, d);
            vector<int> values;
            for (int r = row, c = col; r < n && c < n; r++, c++) values.push_back(grid[r][c]);
            vector<int> ordered = values;
            sort(ordered.begin(), ordered.end());
            // On or below the main diagonal (d <= 0) the largest comes first; above it the smallest does.
            if (d <= 0) reverse(ordered.begin(), ordered.end());
            int k = 0;
            for (int r = row, c = col; r < n && c < n; r++, c++) result[r][c] = ordered[k++];
        }
        return result;
    }
};
