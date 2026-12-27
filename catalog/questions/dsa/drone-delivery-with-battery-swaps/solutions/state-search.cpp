#include <vector>
#include <deque>
using namespace std;

class Solution {
public:
    int minMoves(vector<vector<int>>& grid, vector<int>& depot, vector<int>& customer, int battery, int vouchers) {
        int rows = grid.size(), cols = grid[0].size();
        int B = battery + 1, V = vouchers + 1;
        const int INF = 1000000000;
        vector<int> dist(rows * cols * B * V, INF);
        auto index = [&](int r, int c, int b, int v) { return ((r * cols + c) * B + b) * V + v; };
        int dr[4] = {1, -1, 0, 0}, dc[4] = {0, 0, 1, -1};
        int start = index(depot[0], depot[1], battery, vouchers);
        dist[start] = 0;
        deque<int> queue;
        queue.push_back(start);
        while (!queue.empty()) {
            int state = queue.front();
            queue.pop_front();
            int v = state % V;
            int rest = state / V;
            int b = rest % B;
            rest /= B;
            int c = rest % cols, r = rest / cols;
            int d = dist[state];
            if (r == customer[0] && c == customer[1]) return d;
            if (v > 0 && b < battery) {
                int nxt = index(r, c, battery, v - 1);
                if (dist[nxt] > d) {
                    dist[nxt] = d;
                    queue.push_front(nxt);
                }
            }
            if (b == 0) continue;
            for (int k = 0; k < 4; k++) {
                int nr = r + dr[k], nc = c + dc[k];
                if (nr < 0 || nr >= rows || nc < 0 || nc >= cols || grid[nr][nc] == 1) continue;
                int nb = grid[nr][nc] == 2 ? battery : b - 1;
                int nxt = index(nr, nc, nb, v);
                if (dist[nxt] > d + 1) {
                    dist[nxt] = d + 1;
                    queue.push_back(nxt);
                }
            }
        }
        return -1;
    }
};
