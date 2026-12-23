#include <algorithm>
#include <array>
#include <functional>
#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    int swimInWater(vector<vector<int>>& grid) {
        int n = grid.size();
        const int dr[] = {1, -1, 0, 0};
        const int dc[] = {0, 0, 1, -1};
        vector<vector<bool>> done(n, vector<bool>(n, false));
        // Each entry is {time, row, column}, the smallest time on top.
        priority_queue<array<int, 3>, vector<array<int, 3>>, greater<array<int, 3>>> heap;
        heap.push({grid[0][0], 0, 0});
        while (!heap.empty()) {
            auto [time, r, c] = heap.top();
            heap.pop();
            if (done[r][c]) {
                continue;
            }
            done[r][c] = true;
            if (r == n - 1 && c == n - 1) {
                return time;
            }
            for (int k = 0; k < 4; k++) {
                int nr = r + dr[k], nc = c + dc[k];
                if (nr >= 0 && nr < n && nc >= 0 && nc < n && !done[nr][nc]) {
                    int height = grid[nr][nc];
                    int wait = max(time, height); // the tallest cell so far decides, not the sum
                    heap.push({wait, nr, nc});
                }
            }
        }
        return -1;
    }
};
