#include <vector>
using namespace std;

class Solution {
public:
    int uniquePaths(int m, int n) {
        // Every cell of the first row and the first column has one route into it: straight along the edge.
        vector<vector<int>> ways(m, vector<int>(n, 1));
        for (int r = 1; r < m; r++) {
            for (int c = 1; c < n; c++) {
                int above = ways[r - 1][c];  // routes whose last move is down
                int left = ways[r][c - 1];  // routes whose last move is right
                ways[r][c] = above + left;
            }
        }
        return ways[m - 1][n - 1];
    }
};
