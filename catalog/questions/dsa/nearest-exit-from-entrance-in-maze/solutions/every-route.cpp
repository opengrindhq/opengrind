#include <set>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int nearestExit(vector<vector<char>>& maze, vector<int>& entrance) {
        // Walk every route that never revisits a cell, and keep the shortest one that ends at an exit.
        struct Entry {
            int r, c, steps;
            set<pair<int, int>> route;
        };
        int rows = maze.size(), cols = maze[0].size();
        int dr[] = {-1, 1, 0, 0};
        int dc[] = {0, 0, -1, 1};
        int best = -1;
        vector<Entry> stack;
        stack.push_back({entrance[0], entrance[1], 0, {{entrance[0], entrance[1]}}});
        while (!stack.empty()) {
            Entry cur = stack.back();
            stack.pop_back();
            int r = cur.r, c = cur.c, steps = cur.steps;
            if (steps > 0 && (r == 0 || r == rows - 1 || c == 0 || c == cols - 1)) {
                if (best == -1 || steps < best) best = steps;
                continue;
            }
            for (int k = 0; k < 4; k++) {
                int nr = r + dr[k], nc = c + dc[k];
                if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && maze[nr][nc] == '.' && !cur.route.count({nr, nc})) {
                    set<pair<int, int>> route = cur.route;
                    route.insert({nr, nc});
                    stack.push_back({nr, nc, steps + 1, route});
                }
            }
        }
        return best;
    }
};
