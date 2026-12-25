#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int largestOverlap(vector<vector<int>>& img1, vector<vector<int>>& img2) {
        int n = img1.size();
        int best = 0;
        // Try every slide, from one full width up or left to one full width down or right.
        for (int dr = -(n - 1); dr < n; dr++) {
            for (int dc = -(n - 1); dc < n; dc++) {
                int overlap = 0;
                for (int r = 0; r < n; r++) {
                    for (int c = 0; c < n; c++) {
                        int r2 = r + dr, c2 = c + dc;
                        if (img1[r][c] == 1 && 0 <= r2 && r2 < n && 0 <= c2 && c2 < n) {
                            // A black cell of img1 lands here, still on the grid.
                            if (img2[r2][c2] == 1) overlap++;
                        }
                    }
                }
                best = max(best, overlap);
            }
        }
        return best;
    }
};
