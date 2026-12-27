#include <set>
#include <utility>
#include <vector>
using namespace std;

struct Region {
    vector<pair<int, int>> cells;
    set<pair<int, int>> threatened;
    int walls = 0;
};

class Solution {
public:
    int containVirus(vector<vector<int>>& isInfected) {
        vector<vector<int>> grid = isInfected;
        int rows = grid.size(), cols = grid[0].size();
        int total = 0;
        while (true) {
            vector<vector<bool>> seen(rows, vector<bool>(cols, false));
            vector<Region> regions;
            for (int r = 0; r < rows; r++) {
                for (int c = 0; c < cols; c++) {
                    if (grid[r][c] == 1 && !seen[r][c]) {
                        regions.push_back(explore(grid, r, c, seen));
                    }
                }
            }
            int best = -1;
            for (int i = 0; i < (int)regions.size(); i++) {
                if (!regions[i].threatened.empty() &&
                    (best < 0 || regions[i].threatened.size() > regions[best].threatened.size())) {
                    best = i;
                }
            }
            if (best < 0) {
                return total;
            }
            int needed = regions[best].walls;
            total += needed;
            for (auto& cell : regions[best].cells) {
                grid[cell.first][cell.second] = 2;
            }
            for (int i = 0; i < (int)regions.size(); i++) {
                if (i != best) {
                    for (auto& cell : regions[i].threatened) {
                        grid[cell.first][cell.second] = 1;
                    }
                }
            }
        }
    }

    Region explore(const vector<vector<int>>& grid, int r, int c, vector<vector<bool>>& seen) {
        int rows = grid.size(), cols = grid[0].size();
        const int dy[] = {1, -1, 0, 0};
        const int dx[] = {0, 0, 1, -1};
        Region reg;
        vector<pair<int, int>> stack;
        stack.push_back(make_pair(r, c));
        seen[r][c] = true;
        while (!stack.empty()) {
            pair<int, int> cur = stack.back();
            stack.pop_back();
            reg.cells.push_back(cur);
            for (int d = 0; d < 4; d++) {
                int ny = cur.first + dy[d], nx = cur.second + dx[d];
                if (ny < 0 || ny >= rows || nx < 0 || nx >= cols) {
                    continue;
                }
                if (grid[ny][nx] == 0) {
                    reg.threatened.insert(make_pair(ny, nx));
                    reg.walls++;
                } else if (grid[ny][nx] == 1 && !seen[ny][nx]) {
                    seen[ny][nx] = true;
                    stack.push_back(make_pair(ny, nx));
                }
            }
        }
        return reg;
    }
};
