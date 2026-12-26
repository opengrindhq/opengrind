#include <algorithm>
#include <set>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int countDistinctIslands(vector<vector<int>>& grid) {
        int m = grid.size(), n = grid[0].size();
        vector<vector<bool>> seen(m, vector<bool>(n, false));
        set<vector<pair<int, int>>> shapes;
        int di[4] = {1, -1, 0, 0};
        int dj[4] = {0, 0, 1, -1};
        for (int si = 0; si < m; si++) {
            for (int sj = 0; sj < n; sj++) {
                if (grid[si][sj] != 1 || seen[si][sj]) continue;
                seen[si][sj] = true;
                vector<pair<int, int>> cells;
                vector<pair<int, int>> stack;
                stack.push_back(make_pair(si, sj));
                while (!stack.empty()) {
                    pair<int, int> cur = stack.back();
                    stack.pop_back();
                    cells.push_back(cur);
                    for (int d = 0; d < 4; d++) {
                        int ni = cur.first + di[d], nj = cur.second + dj[d];
                        if (ni >= 0 && ni < m && nj >= 0 && nj < n && grid[ni][nj] == 1 && !seen[ni][nj]) {
                            seen[ni][nj] = true;
                            stack.push_back(make_pair(ni, nj));
                        }
                    }
                }
                vector<pair<int, int>> name = shapeKey(cells);
                shapes.insert(name);
            }
        }
        return (int)shapes.size();
    }

private:
    // The smallest key of the eight copies. Each copy is slid so its smallest row and column are 0.
    static vector<pair<int, int>> shapeKey(const vector<pair<int, int>>& cells) {
        vector<pair<int, int>> best;
        for (int swap = 0; swap < 2; swap++) {
            for (int sx = -1; sx <= 1; sx += 2) {
                for (int sy = -1; sy <= 1; sy += 2) {
                    vector<pair<int, int>> moved;
                    int loX = 1 << 30, loY = 1 << 30;
                    for (size_t k = 0; k < cells.size(); k++) {
                        int x = cells[k].first, y = cells[k].second;
                        int a = swap ? y * sx : x * sx;
                        int b = swap ? x * sy : y * sy;
                        moved.push_back(make_pair(a, b));
                        loX = min(loX, a);
                        loY = min(loY, b);
                    }
                    for (size_t k = 0; k < moved.size(); k++) {
                        moved[k].first -= loX;
                        moved[k].second -= loY;
                    }
                    sort(moved.begin(), moved.end());
                    if (best.empty() || moved < best) best = moved;
                }
            }
        }
        return best;
    }
};
