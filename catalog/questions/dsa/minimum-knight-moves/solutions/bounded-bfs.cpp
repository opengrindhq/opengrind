#include <algorithm>
#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int minKnightMoves(int x, int y) {
        const int margin = 4;  // room for a route that swings past the origin or the target
        int loX = min(0, x) - margin, hiX = max(0, x) + margin;
        int loY = min(0, y) - margin, hiY = max(0, y) + margin;
        int w = hiX - loX + 1, h = hiY - loY + 1;
        vector<pair<int, int>> jumps = {{1, 2}, {2, 1}, {2, -1}, {1, -2}, {-1, -2}, {-2, -1}, {-2, 1}, {-1, 2}};
        vector<vector<int>> dist(w, vector<int>(h, -1));  // the fewest moves to each square; -1 is no number yet
        dist[0 - loX][0 - loY] = 0;
        queue<pair<int, int>> queue;
        queue.push({0, 0});
        while (!queue.empty()) {
            int cx = queue.front().first, cy = queue.front().second;
            queue.pop();
            int moves = dist[cx - loX][cy - loY];
            if (cx == x && cy == y) return moves;
            for (auto [dx, dy] : jumps) {
                int nx = cx + dx, ny = cy + dy;
                if (nx < loX || nx > hiX || ny < loY || ny > hiY) continue;
                if (dist[nx - loX][ny - loY] != -1) continue;
                dist[nx - loX][ny - loY] = moves + 1;
                queue.push({nx, ny});
            }
        }
        return -1;
    }
};
