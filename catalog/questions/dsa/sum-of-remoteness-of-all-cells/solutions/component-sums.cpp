#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    long long sumRemoteness(vector<vector<int>>& grid) {
        int n = grid.size();
        long long total = 0;
        for (auto& row : grid)
            for (int v : row)
                if (v != -1) total += v;
        vector<vector<bool>> seen(n, vector<bool>(n, false));
        int dx[4] = {1, -1, 0, 0};
        int dy[4] = {0, 0, 1, -1};
        long long answer = 0;
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < n; j++) {
                if (grid[i][j] == -1 || seen[i][j]) continue;
                seen[i][j] = true;
                vector<pair<int, int>> stack;
                stack.push_back(make_pair(i, j));
                long long size = 0, part = 0;
                while (!stack.empty()) {
                    pair<int, int> cur = stack.back();
                    stack.pop_back();
                    int x = cur.first, y = cur.second;
                    size++;
                    part += grid[x][y];
                    for (int d = 0; d < 4; d++) {
                        int nx = x + dx[d], ny = y + dy[d];
                        if (nx >= 0 && nx < n && ny >= 0 && ny < n && grid[nx][ny] != -1 && !seen[nx][ny]) {
                            seen[nx][ny] = true;
                            stack.push_back(make_pair(nx, ny));
                        }
                    }
                }
                long long outside = total - part; // what each cell of this group can't reach
                long long adds = size * outside;
                answer += adds;
            }
        }
        return answer;
    }
};
