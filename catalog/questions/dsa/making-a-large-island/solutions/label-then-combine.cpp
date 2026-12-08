#include <algorithm>
#include <queue>
#include <set>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int largestIsland(vector<vector<int>>& grid) {
        int n = grid.size();
        int dr[] = {-1, 1, 0, 0};
        int dc[] = {0, 0, -1, 1};
        vector<vector<int>> label(n, vector<int>(n, 0));  // 0 means no island yet; islands are numbered from 1
        vector<int> sizes(n * n + 1, 0);                  // sizes[k] is the size of island k
        int count = 0;
        for (int si = 0; si < n; si++) {
            for (int sj = 0; sj < n; sj++) {
                if (grid[si][sj] != 1 || label[si][sj] != 0) continue;
                int k = ++count;
                label[si][sj] = k;
                queue<pair<int, int>> q;
                q.push({si, sj});
                while (!q.empty()) {
                    pair<int, int> cur = q.front();
                    q.pop();
                    sizes[k]++;
                    for (int d = 0; d < 4; d++) {
                        int ni = cur.first + dr[d], nj = cur.second + dc[d];
                        if (ni >= 0 && ni < n && nj >= 0 && nj < n && grid[ni][nj] == 1 && label[ni][nj] == 0) {
                            label[ni][nj] = k;
                            q.push({ni, nj});
                        }
                    }
                }
            }
        }
        int best = 0;
        for (int k = 1; k <= count; k++) best = max(best, sizes[k]);  // the answer if nothing is flipped
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < n; j++) {
                if (grid[i][j] != 0) continue;
                // Count each island once, even when several sides of this zero touch it.
                set<int> seen;
                for (int d = 0; d < 4; d++) {
                    int ni = i + dr[d], nj = j + dc[d];
                    if (ni >= 0 && ni < n && nj >= 0 && nj < n && label[ni][nj] != 0) seen.insert(label[ni][nj]);
                }
                int total = 1;
                for (int k : seen) total += sizes[k];
                best = max(best, total);
            }
        }
        return best;
    }
};
