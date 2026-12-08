#include <algorithm>
#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int minKnightMoves(int x, int y) {
        const int margin = 4;
        int loX = min(0, x) - margin, hiX = max(0, x) + margin;
        int loY = min(0, y) - margin, hiY = max(0, y) + margin;
        int w = hiX - loX + 1, h = hiY - loY + 1;
        auto index = [&](int px, int py) { return (px - loX) * h + (py - loY); };
        int dxs[] = {1, 2, 2, 1, -1, -2, -2, -1};
        int dys[] = {2, 1, -1, -2, -2, -1, 1, 2};
        vector<int> dist(w * h, -1);
        queue<pair<int, int>> q;
        dist[index(0, 0)] = 0;
        q.push({0, 0});
        while (!q.empty()) {
            pair<int, int> cur = q.front();
            q.pop();
            if (cur.first == x && cur.second == y) return dist[index(x, y)];
            for (int k = 0; k < 8; k++) {
                int nx = cur.first + dxs[k], ny = cur.second + dys[k];
                if (nx < loX || nx > hiX || ny < loY || ny > hiY) continue;
                if (dist[index(nx, ny)] != -1) continue;
                dist[index(nx, ny)] = dist[index(cur.first, cur.second)] + 1;
                q.push({nx, ny});
            }
        }
        return -1;
    }
};
