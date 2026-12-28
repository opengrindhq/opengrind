#include <algorithm>
#include <cstdlib>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    bool usable(const vector<vector<bool>>& grid, int r, int c, int side) {
        for (int i = r; i < r + side; i++)
            for (int j = c; j < c + side; j++)
                if (!grid[i][j]) return false;
        return true;
    }

    int largestSquarePair(vector<vector<bool>>& grid) {
        int rows = grid.size(), cols = grid[0].size();
        for (int side = min(rows, cols); side > 0; side--) {
            // Every usable square of this side, as the row and column of its top-left cell.
            vector<pair<int, int>> squares;
            for (int r = 0; r + side <= rows; r++)
                for (int c = 0; c + side <= cols; c++)
                    if (usable(grid, r, c, side)) squares.push_back({r, c});
            for (int second = 0; second < (int)squares.size(); second++) {
                for (int first = 0; first < second; first++) {
                    int rowGap = squares[second].first - squares[first].first;
                    int colGap = abs(squares[second].second - squares[first].second);
                    bool apart = rowGap >= side || colGap >= side;
                    if (apart) return side;
                }
            }
        }
        return 0;
    }
};
