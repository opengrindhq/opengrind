#include <algorithm>
#include <vector>
using namespace std;

class Solution {
    int rows, cols;
    vector<vector<int>> changes;

    int fewestFrom(int j, int before) {
        if (j == cols) return 0;
        int fewest = rows * cols;
        for (int v = 0; v < 10; v++) {
            if (v != before) fewest = min(fewest, changes[j][v] + fewestFrom(j + 1, v));
        }
        return fewest;
    }

public:
    int minimumOperations(vector<vector<int>>& grid) {
        rows = grid.size();
        cols = grid[0].size();
        // changes[j][v]: how many cells of column j must change to make it all v.
        changes.assign(cols, vector<int>(10, rows));
        for (auto& row : grid) {
            for (int col = 0; col < cols; col++) changes[col][row[col]]--;
        }
        return fewestFrom(0, -1);
    }
};
