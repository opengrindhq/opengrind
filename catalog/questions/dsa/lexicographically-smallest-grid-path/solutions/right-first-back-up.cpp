#include <vector>
using namespace std;

class Solution {
    // Can a route continue through (r, c)? If so, path is left holding it.
    bool walk(const vector<vector<int>>& grid, int r, int c, vector<vector<int>>& path) {
        int n = grid.size(), m = grid[0].size();
        if (r == n || c == m || grid[r][c] == 1) return false;
        path.push_back({r, c});
        if (r == n - 1 && c == m - 1) return true;
        // right first: the smaller next cell
        if (walk(grid, r, c + 1, path) || walk(grid, r + 1, c, path)) return true;
        path.pop_back();  // neither move worked, so back up
        return false;
    }

public:
    vector<vector<int>> lexSmallestPath(vector<vector<int>>& grid) {
        vector<vector<int>> route;
        if (!walk(grid, 0, 0, route)) return {{-1, -1}};
        return route;
    }
};
