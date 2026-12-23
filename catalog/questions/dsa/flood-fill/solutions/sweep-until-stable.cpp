#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> floodFill(vector<vector<int>>& image, int sr, int sc, int color) {
        int old = image[sr][sc];
        if (old == color) return image;
        int m = image.size(), n = image[0].size();
        vector<vector<bool>> inside(m, vector<bool>(n, false));
        inside[sr][sc] = true;
        bool changed = true;
        while (changed) {
            vector<pair<int, int>> joined;  // The cells this scan adds to the region.
            for (int r = 0; r < m; r++) {
                for (int c = 0; c < n; c++) {
                    if (inside[r][c] || image[r][c] != old) continue;
                    if ((r > 0 && inside[r - 1][c]) || (r + 1 < m && inside[r + 1][c])
                            || (c > 0 && inside[r][c - 1]) || (c + 1 < n && inside[r][c + 1])) {
                        inside[r][c] = true;
                        joined.push_back({r, c});
                    }
                }
            }
            changed = !joined.empty();
        }
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                if (inside[r][c]) image[r][c] = color;
            }
        }
        return image;
    }
};
