#include <algorithm>
#include <vector>
using namespace std;

class Solution {
    int m, n;

    // The longest path that starts at (i, j), which holds value, found by trying every larger neighbour, with no memory.
    int walk(const vector<vector<int>>& matrix, int i, int j, int value) {
        const int di[4] = {1, -1, 0, 0};
        const int dj[4] = {0, 0, 1, -1};
        int best = 1;
        for (int move = 0; move < 4; move++) {
            int a = i + di[move], b = j + dj[move];
            if (a >= 0 && a < m && b >= 0 && b < n && matrix[a][b] > value)
                best = max(best, 1 + walk(matrix, a, b, matrix[a][b]));
        }
        return best;
    }

public:
    int longestIncreasingPath(vector<vector<int>>& matrix) {
        m = matrix.size();
        n = matrix[0].size();
        int longest = 1;
        for (int r = 0; r < m; r++)
            for (int c = 0; c < n; c++) {
                int length = walk(matrix, r, c, matrix[r][c]);
                int before = longest;
                longest = max(before, length);
            }
        return longest;
    }
};
