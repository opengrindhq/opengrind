#include <array>
#include <climits>
#include <functional>
#include <queue>
#include <tuple>
#include <vector>
using namespace std;

class Solution {
public:
    int minPathCost(vector<vector<int>>& grid) {
        int rows = grid.size(), cols = grid[0].size();
        // The least total known for each cell.
        vector<vector<int>> best(rows, vector<int>(cols, INT_MAX));
        // Entries are (total, row, column), smallest total first.
        priority_queue<tuple<int, int, int>, vector<tuple<int, int, int>>, greater<>> heap;
        best[0][0] = grid[0][0];
        heap.emplace(grid[0][0], 0, 0);
        int dr[] = {-1, 1, 0, 0}, dc[] = {0, 0, -1, 1};
        while (!heap.empty()) {
            auto [cost, r, c] = heap.top();
            heap.pop();
            vector<array<int, 4>> found;  // the cells given a total from here: row, column, own cost, total
            if (r == rows - 1 && c == cols - 1) return cost;
            if (cost > best[r][c]) continue;
            for (int k = 0; k < 4; k++) {
                int nr = r + dr[k], nc = c + dc[k];
                if (nr >= 0 && nr < rows && nc >= 0 && nc < cols) {
                    int total = cost + grid[nr][nc];
                    if (total < best[nr][nc]) {
                        best[nr][nc] = total;
                        found.push_back({nr, nc, grid[nr][nc], total});
                        heap.emplace(total, nr, nc);
                    }
                }
            }
        }
        return best[rows - 1][cols - 1];
    }
};
