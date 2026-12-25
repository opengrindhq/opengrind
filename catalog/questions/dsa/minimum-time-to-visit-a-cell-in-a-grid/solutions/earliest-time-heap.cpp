#include <array>
#include <climits>
#include <functional>
#include <queue>
#include <tuple>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumTime(vector<vector<int>>& grid) {
        int m = grid.size(), n = grid[0].size();
        // If both neighbours of the start are still closed at second 1, there is nowhere to step.
        if (grid[0][1] > 1 && grid[1][0] > 1) return -1;
        // The earliest second you can stand on each cell.
        vector<vector<int>> best(m, vector<int>(n, INT_MAX));
        best[0][0] = 0;
        priority_queue<tuple<int, int, int>, vector<tuple<int, int, int>>, greater<>> heap;
        heap.push({0, 0, 0});
        int dr[4] = {1, -1, 0, 0}, dc[4] = {0, 0, 1, -1};
        while (!heap.empty()) {
            auto [t, r, c] = heap.top();
            heap.pop();
            vector<array<int, 5>> found;  // the cells given a second from here: row, column, step, opens, arrive
            if (t > best[r][c]) continue;
            if (r == m - 1 && c == n - 1) return t;
            int step = t + 1;  // the first second you could step to a neighbour
            for (int d = 0; d < 4; d++) {
                int nr = r + dr[d], nc = c + dc[d];
                if (nr < 0 || nr >= m || nc < 0 || nc >= n) continue;
                int opens = grid[nr][nc], arrive = step;
                // Stepping back and forth costs two seconds at a time, so a closed cell is
                // entered when it opens if that is an even wait, and one second later if not.
                if (opens > step) arrive = (opens - step) % 2 == 0 ? opens : opens + 1;
                if (arrive < best[nr][nc]) {
                    found.push_back({nr, nc, step, opens, arrive});
                    best[nr][nc] = arrive;
                    heap.push({arrive, nr, nc});
                }
            }
        }
        return -1;
    }
};
