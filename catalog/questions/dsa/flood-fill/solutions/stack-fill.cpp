#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> floodFill(vector<vector<int>>& image, int sr, int sc, int color) {
        int old = image[sr][sc];
        if (old == color) return image;
        int m = image.size(), n = image[0].size();
        image[sr][sc] = color;
        vector<pair<int, int>> stack = {{sr, sc}};
        const int dr[] = {-1, 1, 0, 0};
        const int dc[] = {0, 0, -1, 1};
        while (!stack.empty()) {
            auto [r, c] = stack.back();
            stack.pop_back();
            // A cell on one of its four sides that still has the old colour joins the region.
            vector<pair<int, int>> joined;
            for (int k = 0; k < 4; k++) {
                int nr = r + dr[k], nc = c + dc[k];
                if (nr >= 0 && nr < m && nc >= 0 && nc < n && image[nr][nc] == old) {
                    joined.push_back({nr, nc});
                }
            }
            for (auto [nr, nc] : joined) {
                image[nr][nc] = color;
                stack.push_back({nr, nc});
            }
        }
        return image;
    }
};
