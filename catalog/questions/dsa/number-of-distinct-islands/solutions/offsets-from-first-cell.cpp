#include <algorithm>
#include <set>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int countDistinctIslands(vector<vector<int>>& grid) {
        int n = grid.size(), m = grid[0].size();
        vector<vector<bool>> seen(n, vector<bool>(m, false));
        set<vector<pair<int, int>>> shapes;
        int dr[] = {1, -1, 0, 0};
        int dc[] = {0, 0, 1, -1};
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < m; j++) {
                if (grid[i][j] != 1 || seen[i][j]) continue;
                // (i, j) is the first cell of a new island: the one every offset is measured from.
                vector<pair<int, int>> shape;
                vector<pair<int, int>> stack = {{i, j}};
                seen[i][j] = true;
                while (!stack.empty()) {
                    pair<int, int> cur = stack.back();
                    stack.pop_back();
                    int r = cur.first, c = cur.second;
                    int down = r - i, right = c - j;  // right is negative for a cell to the left
                    shape.push_back({down, right});
                    for (int d = 0; d < 4; d++) {
                        int nr = r + dr[d], nc = c + dc[d];
                        if (nr >= 0 && nr < n && nc >= 0 && nc < m && grid[nr][nc] == 1 && !seen[nr][nc]) {
                            seen[nr][nc] = true;
                            stack.push_back({nr, nc});
                        }
                    }
                }
                sort(shape.begin(), shape.end());
                const auto& key = shape;
                bool isNew = shapes.find(key) == shapes.end();
                if (isNew) shapes.insert(key);
            }
        }
        return shapes.size();
    }
};
