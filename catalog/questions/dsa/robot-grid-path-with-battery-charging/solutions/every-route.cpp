#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
    using Route = vector<pair<int, int>>;

    // Adds every way to carry path on to the destination without entering a cell twice.
    void allRoutes(vector<vector<char>>& grid, Route& path, vector<Route>& routes) {
        auto [r, c] = path.back();
        if (grid[r][c] == 'T') {
            routes.push_back(path);
            return;
        }
        int rows = grid.size(), cols = grid[0].size();
        int dr[4] = {0, 1, 0, -1};
        int dc[4] = {1, 0, -1, 0};
        for (int k = 0; k < 4; k++) {
            int nr = r + dr[k], nc = c + dc[k];
            if (nr < 0 || nr >= rows || nc < 0 || nc >= cols) continue;
            if (find(path.begin(), path.end(), make_pair(nr, nc)) != path.end()) continue;
            path.push_back({nr, nc});
            allRoutes(grid, path, routes);
            path.pop_back();
        }
    }

public:
    vector<int> minCostRoute(vector<vector<char>>& grid) {
        Route path;
        for (int r = 0; r < (int)grid.size(); r++) {
            for (int c = 0; c < (int)grid[0].size(); c++) {
                if (grid[r][c] == 'S') path.push_back({r, c});
            }
        }
        vector<Route> routes;
        allRoutes(grid, path, routes);
        vector<int> best;
        for (const Route& route : routes) {
            int charges = 0;
            for (auto [r, c] : route) charges += grid[r][c] == 'C';
            int moves = (int)route.size() - 1;
            int battery = moves - charges;  // every move uses one charge or one battery
            vector<int> cost = {charges, battery, moves};
            // Vectors compare left to right, so the first number that differs decides.
            if (best.empty() || cost < best) best = cost;
        }
        return best;
    }
};
