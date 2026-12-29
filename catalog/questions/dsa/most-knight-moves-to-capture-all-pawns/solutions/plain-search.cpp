#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    // Fewest knight moves from (sx, sy) to every cell, cell (x, y) stored as x * 50 + y.
    vector<int> knightDistances(int sx, int sy) {
        vector<int> dist(2500, -1);
        int dx[8] = {1, 2, 2, 1, -1, -2, -2, -1};
        int dy[8] = {2, 1, -1, -2, -2, -1, 1, 2};
        queue<int> q;
        dist[sx * 50 + sy] = 0;
        q.push(sx * 50 + sy);
        while (!q.empty()) {
            int cur = q.front();
            q.pop();
            int x = cur / 50, y = cur % 50;
            for (int k = 0; k < 8; k++) {
                int nx = x + dx[k], ny = y + dy[k];
                if (nx >= 0 && nx < 50 && ny >= 0 && ny < 50 && dist[nx * 50 + ny] < 0) {
                    dist[nx * 50 + ny] = dist[cur] + 1;
                    q.push(nx * 50 + ny);
                }
            }
        }
        return dist;
    }

    // The total of the rest of the game, with the pawns in left still standing and the knight at pos.
    int play(vector<vector<int>>& cost, int n, vector<int>& left, int pos) {
        if (left.empty()) return 0;
        bool adaTurn = (n - (int)left.size()) % 2 == 0;
        bool found = false;
        int best = 0;
        for (int j : left) {
            vector<int> rest;
            for (int p : left) if (p != j) rest.push_back(p);
            int total = cost[pos][j] + play(cost, n, rest, j);
            if (!found || (adaTurn ? total > best : total < best)) best = total;
            found = true;
        }
        return best;
    }

    int maxMoves(int kx, int ky, vector<vector<int>>& positions) {
        int n = positions.size();
        vector<pair<int, int>> cells;
        cells.push_back({kx, ky});
        for (auto& p : positions) cells.push_back({p[0], p[1]});
        vector<vector<int>> cost(n + 1, vector<int>(n + 1));
        for (int a = 0; a <= n; a++) {
            vector<int> d = knightDistances(cells[a].first, cells[a].second);
            for (int b = 0; b <= n; b++) cost[a][b] = d[cells[b].first * 50 + cells[b].second];
        }
        vector<int> left;
        for (int j = 1; j <= n; j++) left.push_back(j);
        return play(cost, n, left, 0);
    }
};
