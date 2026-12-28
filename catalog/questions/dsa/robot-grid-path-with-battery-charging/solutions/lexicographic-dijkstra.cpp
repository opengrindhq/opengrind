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
        int sr = 0, sc = 0;
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                if (grid[r][c] == 'S') { sr = r; sc = c; }
            }
        }
        using Cost = array<int, 3>;  // charges, battery, moves
        using Item = pair<Cost, pair<int, int>>;
        struct Try { int nr, nc; Cost nxt, before; };
        vector<vector<Cost>> best(rows, vector<Cost>(cols, Cost{INT_MAX, INT_MAX, INT_MAX}));
        priority_queue<Item, vector<Item>, greater<Item>> heap;
        best[sr][sc] = Cost{0, 0, 0};
        heap.push({Cost{0, 0, 0}, {sr, sc}});
        int dr[4] = {1, -1, 0, 0};
        int dc[4] = {0, 0, -1, 1};
        while (!heap.empty()) {
            auto [cost, cell] = heap.top();
            heap.pop();
            auto [r, c] = cell;
            vector<Try> tried;  // only for the pictures: each neighbour's row, column, cost this way, best before
            if (cost > best[r][c]) continue;
            auto [charges, battery, moves] = cost;
            if (grid[r][c] == 'T') return {charges, battery, moves};
            for (int k = 0; k < 4; k++) {
                int nr = r + dr[k], nc = c + dc[k];
                if (nr < 0 || nr >= rows || nc < 0 || nc >= cols) continue;
                Cost nxt = grid[nr][nc] == 'C' ? Cost{charges + 1, battery, moves + 1}
                                               : Cost{charges, battery + 1, moves + 1};
                tried.push_back({nr, nc, nxt, best[nr][nc]});
                // Arrays compare left to right, so the first number that differs decides.
                if (nxt < best[nr][nc]) {
                    best[nr][nc] = nxt;
                    heap.push({nxt, {nr, nc}});
                }
            }
        }
        return {};
    }
};
