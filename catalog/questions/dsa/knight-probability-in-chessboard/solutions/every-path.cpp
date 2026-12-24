#include <vector>
using namespace std;

class Solution {
    const int dr[8] = {1, 2, 2, 1, -1, -2, -2, -1};
    const int dc[8] = {2, 1, -1, -2, -2, -1, 1, 2};

    double stayChance(int n, int r, int c, int jumpsLeft) {
        if (jumpsLeft == 0) return 1.0;
        double total = 0.0;
        for (int m = 0; m < 8; m++) {
            int nr = r + dr[m], nc = c + dc[m];
            if (nr >= 0 && nr < n && nc >= 0 && nc < n) {
                total += stayChance(n, nr, nc, jumpsLeft - 1);
            }
        }
        return total / 8;
    }

public:
    double knightProbability(int n, int k, int row, int column) {
        double answer = stayChance(n, row, column, k);
        return answer;
    }
};
