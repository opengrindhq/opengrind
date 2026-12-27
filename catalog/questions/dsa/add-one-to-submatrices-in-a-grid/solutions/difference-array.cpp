#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> rangeAddQueries(int n, vector<vector<int>>& queries) {
        // diff holds four marks for each rectangle, with a spare row and column for the marks past the edge.
        vector<vector<int>> diff(n + 1, vector<int>(n + 1, 0));
        for (auto& q : queries) {
            int r1 = q[0], c1 = q[1], r2 = q[2], c2 = q[3];
            diff[r1][c1] += 1;
            diff[r1][c2 + 1] -= 1;
            diff[r2 + 1][c1] -= 1;
            diff[r2 + 1][c2 + 1] += 1;
        }
        // Turn the marks into counts: a cell's count is its own mark plus every mark above it, left of it, or both.
        for (int r = 0; r <= n; r++) {
            for (int c = 0; c <= n; c++) {
                if (r) {
                    diff[r][c] += diff[r - 1][c];
                }
                if (c) {
                    diff[r][c] += diff[r][c - 1];
                }
                if (r && c) {
                    // The count above and the count on the left both hold this one, so take it off once.
                    diff[r][c] -= diff[r - 1][c - 1];
                }
            }
        }
        vector<vector<int>> mat(n, vector<int>(n));
        for (int r = 0; r < n; r++) {
            for (int c = 0; c < n; c++) {
                mat[r][c] = diff[r][c];
            }
        }
        return mat;
    }
};
