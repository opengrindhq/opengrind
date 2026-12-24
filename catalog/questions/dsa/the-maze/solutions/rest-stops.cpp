#include <set>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    bool canStopAt(vector<vector<int>>& maze, vector<int>& start, vector<int>& destination) {
        int rows = maze.size(), cols = maze[0].size();
        int dr[4] = {-1, 1, 0, 0};
        int dc[4] = {0, 0, -1, 1};
        set<pair<int, int>> seen;
        vector<pair<int, int>> todo = {{start[0], start[1]}};
        seen.insert(todo[0]);
        while (!todo.empty()) {
            auto [r, c] = todo.back();
            todo.pop_back();
            vector<pair<int, int>> ends;  // where the four rolls from here stop
            if (r == destination[0] && c == destination[1]) return true;
            for (int k = 0; k < 4; k++) {
                // Roll until the next cell is a wall. Only the last empty cell is a stop.
                int nr = r, nc = c;
                while (nr + dr[k] >= 0 && nr + dr[k] < rows && nc + dc[k] >= 0 && nc + dc[k] < cols &&
                       maze[nr + dr[k]][nc + dc[k]] == 0) {
                    nr += dr[k];
                    nc += dc[k];
                }
                ends.push_back({nr, nc});
                if (!seen.count({nr, nc})) {
                    seen.insert({nr, nc});
                    todo.push_back({nr, nc});
                }
            }
        }
        return false;
    }
};
