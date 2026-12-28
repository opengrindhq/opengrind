#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> rotateGrid(vector<vector<int>>& grid, int k) {
        int m = grid.size(), n = grid[0].size();
        vector<vector<int>> result = grid;
        for (int layer = 0; layer < min(m, n) / 2; layer++) {
            int top = layer, left = layer;
            int bottom = m - 1 - layer, right = n - 1 - layer;
            // The ring's cells in clockwise order, starting at the top-left corner.
            vector<pair<int, int>> cells;
            for (int c = left; c < right; c++) cells.push_back(make_pair(top, c));
            for (int r = top; r < bottom; r++) cells.push_back(make_pair(r, right));
            for (int c = right; c > left; c--) cells.push_back(make_pair(bottom, c));
            for (int r = bottom; r > top; r--) cells.push_back(make_pair(r, left));
            int size = cells.size();
            vector<int> values;
            for (int i = 0; i < size; i++) values.push_back(grid[cells[i].first][cells[i].second]);
            int shift = k % size;
            for (int i = 0; i < size; i++) {
                // After k turns, the value `shift` places ahead has arrived at this cell.
                int source = (i + shift) % size;
                result[cells[i].first][cells[i].second] = values[source];
            }
        }
        return result;
    }
};
