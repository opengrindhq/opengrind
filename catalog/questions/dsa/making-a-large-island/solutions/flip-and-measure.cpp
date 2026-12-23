#include <algorithm>
#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int largestIsland(vector<vector<int>>& grid) {
        int n = grid.size();
        int dr[] = {-1, 1, 0, 0};
        int dc[] = {0, 0, -1, 1};
        int best = 0;
        for (int si = 0; si < n; si++) {
            for (int sj = 0; sj < n; sj++) {
                if (grid[si][sj] == 1) continue;
                grid[si][sj] = 1;  // flip this zero, measure the island it joins, then put the zero back
                vector<vector<bool>> seen(n, vector<bool>(n, false));
                seen[si][sj] = true;
                int size = 0;
                queue<pair<int, int>> q;
                q.push({si, sj});
                while (!q.empty()) {
                    pair<int, int> cur = q.front();
                    q.pop();
                    size++;
                    for (int d = 0; d < 4; d++) {
                        int ni = cur.first + dr[d], nj = cur.second + dc[d];
                        if (ni >= 0 && ni < n && nj >= 0 && nj < n && grid[ni][nj] == 1 && !seen[ni][nj]) {
                            seen[ni][nj] = true;
                            q.push({ni, nj});
                        }
                    }
                }
                best = max(best, size);
                grid[si][sj] = 0;
            }
        }
        return best > 0 ? best : n * n;  // with no zero at all, the grid is one island
    }
};
