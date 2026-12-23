#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    void fillDistances(vector<vector<int>>& rooms) {
        const int INF = 2147483647;  // an open room with no distance yet
        int m = rooms.size(), n = rooms[0].size();
        vector<pair<int, int>> queue;
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                if (rooms[r][c] == 0) queue.push_back({r, c});
            }
        }
        const int dr[] = {1, -1, 0, 0};
        const int dc[] = {0, 0, 1, -1};
        size_t head = 0;
        while (head < queue.size()) {
            auto [r, c] = queue[head];
            head++;
            int distance = rooms[r][c] + 1;
            for (int k = 0; k < 4; k++) {
                int nr = r + dr[k], nc = c + dc[k];
                if (nr >= 0 && nr < m && nc >= 0 && nc < n && rooms[nr][nc] == INF) {
                    rooms[nr][nc] = distance;
                    queue.push_back({nr, nc});
                }
            }
        }
    }
};
