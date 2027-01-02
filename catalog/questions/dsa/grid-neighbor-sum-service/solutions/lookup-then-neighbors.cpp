#include <vector>
using namespace std;

class NeighborSum {
public:
    NeighborSum(vector<vector<int>>& grid) : grid(grid), n(grid.size()), where(n * n) {
        for (int row = 0; row < n; row++)
            for (int col = 0; col < n; col++) where[grid[row][col]] = {row, col};
    }

    int adjacentSum(int value) {
        return sumAround(value, {{-1, 0}, {1, 0}, {0, -1}, {0, 1}});
    }

    int diagonalSum(int value) {
        return sumAround(value, {{-1, -1}, {-1, 1}, {1, -1}, {1, 1}});
    }

private:
    vector<vector<int>> grid;
    int n;
    vector<pair<int, int>> where;  // where[value] is its row and column

    int sumAround(int value, const vector<pair<int, int>>& steps) {
        auto [row, col] = where[value];
        int total = 0;
        for (const auto& [dr, dc] : steps) {
            int r = row + dr, c = col + dc;
            bool inside = 0 <= r && r < n && 0 <= c && c < n;
            int add = inside ? grid[r][c] : 0;
            total += add;
        }
        return total;
    }
};
