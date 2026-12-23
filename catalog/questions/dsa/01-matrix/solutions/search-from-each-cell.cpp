#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> updateMatrix(vector<vector<int>>& mat) {
        int m = mat.size(), n = mat[0].size();
        vector<vector<int>> result(m, vector<int>(n, 0));
        const int dr[] = {-1, 1, 0, 0};
        const int dc[] = {0, 0, -1, 1};
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                if (mat[r][c] == 0) continue;
                vector<vector<bool>> seen(m, vector<bool>(n, false));
                seen[r][c] = true;
                vector<pair<int, int>> frontier = {{r, c}};
                int steps = 0;
                while (!hasZero(mat, frontier)) {
                    steps++;
                    vector<pair<int, int>> nxt;
                    for (auto [y, x] : frontier) {
                        for (int k = 0; k < 4; k++) {
                            int ny = y + dr[k], nx = x + dc[k];
                            if (ny >= 0 && ny < m && nx >= 0 && nx < n && !seen[ny][nx]) {
                                seen[ny][nx] = true;
                                nxt.push_back({ny, nx});
                            }
                        }
                    }
                    frontier = nxt;
                }
                result[r][c] = steps;
            }
        }
        return result;
    }

private:
    bool hasZero(const vector<vector<int>>& mat, const vector<pair<int, int>>& frontier) {
        for (auto [y, x] : frontier) {
            if (mat[y][x] == 0) return true;
        }
        return false;
    }
};
