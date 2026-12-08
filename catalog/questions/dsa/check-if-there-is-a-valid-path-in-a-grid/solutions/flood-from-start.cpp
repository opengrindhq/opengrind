#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    bool hasValidPath(vector<vector<int>>& grid) {
        const int dr[4] = {-1, 1, 0, 0};
        const int dc[4] = {0, 0, -1, 1};
        const int bit[4] = {1, 2, 4, 8};
        const int opp[4] = {1, 0, 3, 2};
        const int open[7] = {0, 12, 3, 6, 10, 5, 9};
        int m = grid.size(), n = grid[0].size();
        vector<vector<bool>> seen(m, vector<bool>(n, false));
        vector<pair<int, int>> stack;
        seen[0][0] = true;
        stack.push_back({0, 0});
        while (!stack.empty()) {
            auto [r, c] = stack.back();
            stack.pop_back();
            if (r == m - 1 && c == n - 1) return true;
            for (int d = 0; d < 4; d++) {
                if (!(open[grid[r][c]] & bit[d])) continue;
                int nr = r + dr[d], nc = c + dc[d];
                if (nr < 0 || nc < 0 || nr >= m || nc >= n || seen[nr][nc]) continue;
                if (!(open[grid[nr][nc]] & bit[opp[d]])) continue;
                seen[nr][nc] = true;
                stack.push_back({nr, nc});
            }
        }
        return false;
    }
};
