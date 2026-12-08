#include <map>
#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int shortestDistance(vector<vector<int>>& maze, vector<int>& start, vector<int>& destination) {
        int rows = maze.size(), cols = maze[0].size();
        int dr[4] = {-1, 1, 0, 0};
        int dc[4] = {0, 0, -1, 1};
        map<pair<int, int>, int> best;
        using Item = pair<int, pair<int, int>>;
        priority_queue<Item, vector<Item>, greater<Item>> heap;
        best[{start[0], start[1]}] = 0;
        heap.push({0, {start[0], start[1]}});
        while (!heap.empty()) {
            auto [dist, cell] = heap.top();
            heap.pop();
            if (cell.first == destination[0] && cell.second == destination[1]) return dist;
            if (dist > best[cell]) continue;
            for (int k = 0; k < 4; k++) {
                int nr = cell.first, nc = cell.second, cells = 0;
                while (nr + dr[k] >= 0 && nr + dr[k] < rows && nc + dc[k] >= 0 && nc + dc[k] < cols &&
                       maze[nr + dr[k]][nc + dc[k]] == 0) {
                    nr += dr[k];
                    nc += dc[k];
                    cells++;
                }
                // A roll costs the number of cells it covers.
                if (cells > 0) {
                    auto it = best.find({nr, nc});
                    if (it == best.end() || dist + cells < it->second) {
                        best[{nr, nc}] = dist + cells;
                        heap.push({dist + cells, {nr, nc}});
                    }
                }
            }
        }
        return -1;
    }
};
