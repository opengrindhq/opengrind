#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    void walk(int r, int c, int n, const vector<vector<int>>& grid, vector<vector<bool>>& seen,
              string& route, vector<string>& routes) {
        if (r == n - 1 && c == n - 1) {
            routes.push_back(route);
            return;
        }
        const int dr[] = {1, 0, 0, -1};
        const int dc[] = {0, -1, 1, 0};
        const char name[] = {'D', 'L', 'R', 'U'};
        for (int k = 0; k < 4; k++) {
            int nr = r + dr[k], nc = c + dc[k];
            if (nr < 0 || nr >= n || nc < 0 || nc >= n) continue;
            if (grid[nr][nc] != 1 || seen[nr][nc]) continue;
            seen[nr][nc] = true;
            route.push_back(name[k]);
            walk(nr, nc, n, grid, seen, route, routes);
            seen[nr][nc] = false;  // free the cell, so another route can use it
            route.pop_back();
        }
    }

    vector<string> findPaths(vector<vector<int>>& grid) {
        int n = grid.size();
        vector<string> routes;
        if (grid[0][0] != 1) return routes;
        vector<vector<bool>> seen(n, vector<bool>(n, false));
        seen[0][0] = true;
        string route;
        walk(0, 0, n, grid, seen, route, routes);
        return routes;
    }
};
