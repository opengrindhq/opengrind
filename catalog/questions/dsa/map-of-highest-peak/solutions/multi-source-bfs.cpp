#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> highestPeak(vector<vector<int>>& isWater) {
        int m = isWater.size(), n = isWater[0].size();
        vector<vector<int>> height(m, vector<int>(n, -1));
        vector<pair<int, int>> queue;
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                if (isWater[r][c] == 1) {
                    height[r][c] = 0;
                    queue.push_back({r, c});
                }
            }
        }
        int dr[] = {1, -1, 0, 0};
        int dc[] = {0, 0, 1, -1};
        size_t head = 0;  // the front of the queue
        while (head < queue.size()) {
            auto [r, c] = queue[head];
            head++;
            int limit = height[r][c] + 1;  // the most a neighbour can be
            for (int k = 0; k < 4; k++) {
                int nr = r + dr[k], nc = c + dc[k];
                if (nr >= 0 && nr < m && nc >= 0 && nc < n && height[nr][nc] == -1) {
                    height[nr][nc] = limit;
                    queue.push_back({nr, nc});
                }
            }
        }
        return height;
    }
};
