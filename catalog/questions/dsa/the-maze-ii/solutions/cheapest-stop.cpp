#include <array>
#include <climits>
#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    int shortestDistance(vector<vector<int>>& maze, vector<int>& start, vector<int>& destination) {
        int rows = maze.size(), cols = maze[0].size();
        int dr[4] = {-1, 1, 0, 0};
        int dc[4] = {0, 0, -1, 1};
        const int INF = INT_MAX;
        vector<vector<int>> best(rows, vector<int>(cols, INF));  // the shortest distance found so far to each stop
        best[start[0]][start[1]] = 0;
        // Each entry is {distance, row, column}; the smallest distance comes out first.
        priority_queue<array<int, 3>, vector<array<int, 3>>, greater<array<int, 3>>> heap;
        heap.push({0, start[0], start[1]});
        while (!heap.empty()) {
            auto [dist, r, c] = heap.top();
            heap.pop();
            vector<array<int, 5>> found;  // the rolls from here that find a shorter way: the stop, cells, new total, old total
            if (r == destination[0] && c == destination[1]) return dist;
            if (dist > best[r][c]) continue;  // a shorter way here was already taken
            for (int k = 0; k < 4; k++) {
                int nr = r, nc = c, cells = 0;
                while (nr + dr[k] >= 0 && nr + dr[k] < rows && nc + dc[k] >= 0 && nc + dc[k] < cols &&
                       maze[nr + dr[k]][nc + dc[k]] == 0) {
                    nr += dr[k];
                    nc += dc[k];
                    cells++;
                }
                int total = dist + cells;  // a roll costs the number of cells it covers
                if (cells > 0 && total < best[nr][nc]) {
                    found.push_back({nr, nc, cells, total, best[nr][nc]});
                    best[nr][nc] = total;
                    heap.push({total, nr, nc});
                }
            }
        }
        return -1;
    }
};
