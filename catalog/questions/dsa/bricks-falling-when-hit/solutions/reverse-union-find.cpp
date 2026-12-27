#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> hitBricks(vector<vector<int>>& grid, vector<vector<int>>& hits) {
        int rows = grid.size(), cols = grid[0].size();
        int roof = rows * cols;
        vector<int> parent(roof + 1), groupSize(roof + 1, 1);
        for (int i = 0; i <= roof; i++) {
            parent[i] = i;
        }
        auto find = [&](int x) {
            while (parent[x] != x) {
                parent[x] = parent[parent[x]];
                x = parent[x];
            }
            return x;
        };
        auto join = [&](int a, int b) {
            a = find(a);
            b = find(b);
            if (a == b) {
                return;
            }
            if (groupSize[a] < groupSize[b]) {
                swap(a, b);
            }
            parent[b] = a;
            groupSize[a] += groupSize[b];
        };

        // Take out every hit brick first, then join what remains into groups.
        vector<vector<int>> board = grid;
        for (auto& hit : hits) {
            board[hit[0]][hit[1]] = 0;
        }
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                if (board[r][c] == 1) {
                    int cell = r * cols + c;
                    if (r == 0) {
                        join(cell, roof);
                    }
                    if (r > 0 && board[r - 1][c] == 1) {
                        join(cell, cell - cols);
                    }
                    if (c > 0 && board[r][c - 1] == 1) {
                        join(cell, cell - 1);
                    }
                }
            }
        }

        // Put the hit bricks back in reverse order. The roof group's growth, less the restored brick, is what fell.
        vector<int> result(hits.size(), 0);
        int dr[4] = {-1, 1, 0, 0};
        int dc[4] = {0, 0, -1, 1};
        int after = groupSize[find(roof)];
        for (int i = (int)hits.size() - 1; i >= 0; i--) {
            int r = hits[i][0], c = hits[i][1];
            if (grid[r][c] == 0) {
                continue;
            }
            int before = after;
            board[r][c] = 1;
            int cell = r * cols + c;
            if (r == 0) {
                join(cell, roof);
            }
            for (int k = 0; k < 4; k++) {
                int nr = r + dr[k], nc = c + dc[k];
                if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && board[nr][nc] == 1) {
                    join(cell, nr * cols + nc);
                }
            }
            after = groupSize[find(roof)];
            result[i] = max(0, after - before - 1);
        }
        return result;
    }
};
