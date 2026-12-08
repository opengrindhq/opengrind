#include <vector>
using namespace std;

class NeighborSum {
    vector<vector<int>> grid;
    int n;
    vector<int> rowOf, colOf;  // where each value sits, indexed by the value

    int sumAround(int value, const int steps[4][2]) {
        int total = 0;
        for (int i = 0; i < 4; i++) {
            int r = rowOf[value] + steps[i][0], c = colOf[value] + steps[i][1];
            if (r >= 0 && r < n && c >= 0 && c < n) total += grid[r][c];
        }
        return total;
    }

public:
    NeighborSum(vector<vector<int>>& grid) : grid(grid), n(grid.size()) {
        rowOf.assign(n * n, 0);
        colOf.assign(n * n, 0);
        for (int r = 0; r < n; r++)
            for (int c = 0; c < n; c++) {
                rowOf[grid[r][c]] = r;
                colOf[grid[r][c]] = c;
            }
    }

    int adjacentSum(int value) {
        static const int steps[4][2] = {{-1, 0}, {1, 0}, {0, -1}, {0, 1}};
        return sumAround(value, steps);
    }

    int diagonalSum(int value) {
        static const int steps[4][2] = {{-1, -1}, {-1, 1}, {1, -1}, {1, 1}};
        return sumAround(value, steps);
    }
};
