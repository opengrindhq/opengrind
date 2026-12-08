#include <array>
#include <climits>
#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> minCostRoute(vector<vector<char>>& grid) {
        int rows = grid.size(), cols = grid[0].size();
        int sr = 0, sc = 0, tr = 0, tc = 0;
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                if (grid[r][c] == 'S') { sr = r; sc = c; }
                else if (grid[r][c] == 'T') { tr = r; tc = c; }
            }
        }
        using Cost = array<int, 3>;
        using Item = pair<Cost, pair<int, int>>;
        vector<vector<Cost>> best(rows, vector<Cost>(cols, Cost{INT_MAX, INT_MAX, INT_MAX}));
        priority_queue<Item, vector<Item>, greater<Item>> pq;
        best[sr][sc] = Cost{0, 0, 0};
        pq.push({Cost{0, 0, 0}, {sr, sc}});
        int dr[4] = {1, -1, 0, 0};
        int dc[4] = {0, 0, 1, -1};
        while (!pq.empty()) {
            Item top = pq.top();
            pq.pop();
            Cost cost = top.first;
            int r = top.second.first, c = top.second.second;
            if (cost > best[r][c]) continue;
            if (r == tr && c == tc) return {cost[0], cost[1], cost[2]};
            for (int k = 0; k < 4; k++) {
                int nr = r + dr[k], nc = c + dc[k];
                if (nr < 0 || nr >= rows || nc < 0 || nc >= cols) continue;
                Cost step = grid[nr][nc] == 'C' ? Cost{1, 0, 1} : Cost{0, 1, 1};
                Cost nxt = {cost[0] + step[0], cost[1] + step[1], cost[2] + step[2]};
                if (nxt < best[nr][nc]) {
                    best[nr][nc] = nxt;
                    pq.push({nxt, {nr, nc}});
                }
            }
        }
        return {};
    }
};
