#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    void fillDistances(vector<vector<int>>& rooms) {
        const int INF = 2147483647;
        int m = rooms.size(), n = rooms[0].size();
        queue<pair<int, int>> q;
        for (int i = 0; i < m; i++)
            for (int j = 0; j < n; j++)
                if (rooms[i][j] == 0) q.push({i, j});
        int dr[] = {1, -1, 0, 0};
        int dc[] = {0, 0, 1, -1};
        while (!q.empty()) {
            pair<int, int> cur = q.front();
            q.pop();
            for (int d = 0; d < 4; d++) {
                int ni = cur.first + dr[d], nj = cur.second + dc[d];
                if (ni >= 0 && ni < m && nj >= 0 && nj < n && rooms[ni][nj] == INF) {
                    rooms[ni][nj] = rooms[cur.first][cur.second] + 1;
                    q.push({ni, nj});
                }
            }
        }
    }
};
