#include <utility>
#include <vector>
using namespace std;

class Solution {
    int n = 0, m = 0;
    vector<pair<int, int>> trail;  // the cells on the route being walked, in order
    vector<vector<bool>> used;

    // Returns the fewest steps from the trail's first cell to goal, or best if no route beats it.
    int walk(const vector<vector<char>>& grid, int r, int c, pair<int, int> goal,
             const vector<pair<int, int>>& moves, int best) {
        trail.push_back({r, c});
        used[r][c] = true;
        if (r == goal.first && c == goal.second) {
            int length = (int)trail.size() - 1;
            if (best < 0 || length < best) best = length;
        } else {
            for (const auto& d : moves) {
                int nr = r + d.first, nc = c + d.second;
                if (nr >= 0 && nr < n && nc >= 0 && nc < m && !used[nr][nc] && grid[nr][nc] != '#')
                    best = walk(grid, nr, nc, goal, moves, best);
            }
        }
        trail.pop_back();
        used[r][c] = false;
        return best;
    }

public:
    int minJourney(vector<vector<char>>& grid) {
        n = grid.size();
        m = grid[0].size();
        used.assign(n, vector<bool>(m, false));
        pair<int, int> start, pickup, delivery;
        for (int r = 0; r < n; r++)
            for (int c = 0; c < m; c++) {
                if (grid[r][c] == 'S') start = {r, c};
                else if (grid[r][c] == 'P') pickup = {r, c};
                else if (grid[r][c] == 'D') delivery = {r, c};
            }
        int first = walk(grid, start.first, start.second, pickup, {{1, 0}, {-1, 0}, {0, 1}, {0, -1}}, -1);
        if (first < 0) return -1;
        int second = walk(grid, pickup.first, pickup.second, delivery, {{1, 0}, {0, 1}}, -1);
        if (second < 0) return -1;
        return first + second;
    }
};
