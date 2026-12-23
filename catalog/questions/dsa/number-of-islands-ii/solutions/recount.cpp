#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countIslands(int n, int m, vector<vector<int>>& positions) {
        vector<vector<bool>> land(n, vector<bool>(m, false));
        int dr[] = {1, -1, 0, 0};
        int dc[] = {0, 0, 1, -1};
        vector<int> answers;
        for (auto& p : positions) {
            int r = p[0], c = p[1];
            land[r][c] = true;
            vector<vector<int>> label(n, vector<int>(m, 0));  // every count starts from nothing
            int islands = 0;
            for (int i = 0; i < n; i++) {
                for (int j = 0; j < m; j++) {
                    if (!land[i][j] || label[i][j] != 0) continue;
                    islands++;
                    label[i][j] = islands;
                    vector<pair<int, int>> stack = {{i, j}};
                    while (!stack.empty()) {
                        auto [x, y] = stack.back();
                        stack.pop_back();
                        for (int d = 0; d < 4; d++) {
                            int nx = x + dr[d], ny = y + dc[d];
                            if (nx < 0 || nx >= n || ny < 0 || ny >= m) continue;
                            if (!land[nx][ny] || label[nx][ny] != 0) continue;
                            label[nx][ny] = islands;
                            stack.push_back({nx, ny});
                        }
                    }
                }
            }
            answers.push_back(islands);
        }
        return answers;
    }
};
