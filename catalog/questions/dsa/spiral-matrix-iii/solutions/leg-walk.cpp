#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> spiralWalk(int rows, int cols, int rStart, int cStart) {
        // East, south, west, north: clockwise on screen, since rows grow downward.
        int moves[4][2] = {{0, 1}, {1, 0}, {0, -1}, {-1, 0}};
        int total = rows * cols;
        vector<vector<int>> cells = {{rStart, cStart}};
        int row = rStart, col = cStart;
        int leg = 1, turn = 0;
        while ((int)cells.size() < total) {
            // Each leg length is used for two legs in a row.
            for (int pass = 0; pass < 2; pass++) {
                int dr = moves[turn][0], dc = moves[turn][1];
                for (int step = 0; step < leg; step++) {
                    row += dr;
                    col += dc;
                    bool inside = row >= 0 && row < rows && col >= 0 && col < cols;
                    if (inside) {
                        cells.push_back({row, col});
                        if ((int)cells.size() == total) {
                            return cells;
                        }
                    }
                }
                turn = (turn + 1) % 4;
            }
            leg++;
        }
        return cells;
    }
};
