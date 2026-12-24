#include <vector>
using namespace std;

class Solution {
public:
    double knightProbability(int n, int k, int row, int column) {
        const int dr[8] = {1, 2, 2, 1, -1, -2, -2, -1};
        const int dc[8] = {2, 1, -1, -2, -2, -1, 1, 2};
        vector<vector<double>> chance(n, vector<double>(n, 0.0));
        chance[row][column] = 1.0;
        for (int jump = 1; jump <= k; jump++) {
            vector<vector<double>> after(n, vector<double>(n, 0.0));
            for (int r = 0; r < n; r++) {
                for (int c = 0; c < n; c++) {
                    double here = chance[r][c];
                    if (here == 0.0) continue;
                    double share = here / 8;
                    int landed = 0;
                    for (int m = 0; m < 8; m++) {
                        int nr = r + dr[m], nc = c + dc[m];
                        if (nr >= 0 && nr < n && nc >= 0 && nc < n) {
                            after[nr][nc] += share;
                            landed++;
                        }
                    }
                    // The shares that jumped off the board. No square gets them, so they are gone.
                    double lost = share * (8 - landed);
                }
            }
            chance = after;
        }
        double total = 0.0;
        for (auto& line : chance)
            for (double v : line) total += v;
        return total;
    }
};
