#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxDifference(vector<vector<int>>& mat) {
        int n = mat.size();
        int ans = -1000000000;
        for (int c = 0; c < n - 1; c++) {
            for (int d = 0; d < n - 1; d++) {
                // The best first cell for (c, d): the largest value strictly below and strictly to the right.
                int partner = mat[c + 1][d + 1];
                for (int a = c + 1; a < n; a++)
                    for (int b = d + 1; b < n; b++)
                        partner = max(partner, mat[a][b]);
                int diff = partner - mat[c][d];
                ans = max(ans, diff);
            }
        }
        return ans;
    }
};
