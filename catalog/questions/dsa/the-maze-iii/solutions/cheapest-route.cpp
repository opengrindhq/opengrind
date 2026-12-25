#include <climits>
#include <queue>
#include <string>
#include <tuple>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    string shortestInstructions(vector<vector<int>>& maze, vector<int>& ball, vector<int>& hole) {
        int rows = maze.size(), cols = maze[0].size();
        const char rolls[4] = {'d', 'l', 'r', 'u'};
        const int dr[4] = {1, 0, 0, -1};
        const int dc[4] = {0, -1, 1, 0};
        const int INF = INT_MAX;
        // The best route found so far to each cell: distance, letters.
        vector<vector<pair<int, string>>> best(rows, vector<pair<int, string>>(cols, {INF, ""}));
        best[ball[0]][ball[1]] = {0, ""};
        // Each entry is (distance, letters, row, column): the shortest comes out first, then the smallest letters.
        using State = tuple<int, string, int, int>;
        priority_queue<State, vector<State>, greater<State>> heap;
        heap.push({0, "", ball[0], ball[1]});
        while (!heap.empty()) {
            auto [dist, letters, r, c] = heap.top();
            heap.pop();
            // The rolls from here that find a better route: where it ends, cells, new distance and letters, old route.
            vector<tuple<int, int, int, int, string, pair<int, string>>> found;
            if (best[r][c] != make_pair(dist, letters)) continue;  // a better route here replaced this one
            if (r == hole[0] && c == hole[1]) return letters;
            for (int k = 0; k < 4; k++) {
                int nr = r, nc = c, cells = 0;
                while (nr + dr[k] >= 0 && nr + dr[k] < rows && nc + dc[k] >= 0 && nc + dc[k] < cols &&
                       maze[nr + dr[k]][nc + dc[k]] == 0) {
                    nr += dr[k];
                    nc += dc[k];
                    cells++;
                    if (nr == hole[0] && nc == hole[1]) break;  // the ball drops into the hole, so the roll ends here
                }
                int total = dist + cells;
                string route = letters + rolls[k];
                if (cells > 0 && make_pair(total, route) < best[nr][nc]) {
                    found.push_back({nr, nc, cells, total, route, best[nr][nc]});
                    best[nr][nc] = {total, route};
                    heap.push({total, route, nr, nc});
                }
            }
        }
        return "impossible";
    }
};
