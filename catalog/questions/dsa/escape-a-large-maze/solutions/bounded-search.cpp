#include <queue>
#include <set>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    bool isEscapePossible(vector<vector<int>>& blocked, vector<int>& source, vector<int>& target) {
        // A closed area made by 200 blocked cells holds fewer cells than LIMIT.
        const int SIZE = 1000000, LIMIT = 20000;
        set<pair<int, int>> walls;
        for (auto& cell : blocked) walls.insert({cell[0], cell[1]});
        // 1: the goal was reached. 0: the search ran out of cells, so the area is closed.
        // -1: the search hit LIMIT, so the area is open.
        auto reach = [&](pair<int, int> start, pair<int, int> goal) {
            set<pair<int, int>> seen = {start};
            queue<pair<int, int>> todo;
            todo.push(start);
            const int dx[4] = {1, -1, 0, 0}, dy[4] = {0, 0, 1, -1};
            while (!todo.empty()) {
                auto [x, y] = todo.front();
                todo.pop();
                if (make_pair(x, y) == goal) return 1;
                for (int d = 0; d < 4; d++) {
                    int nx = x + dx[d], ny = y + dy[d];
                    if (nx < 0 || ny < 0 || nx >= SIZE || ny >= SIZE) continue;
                    if (walls.count({nx, ny}) || seen.count({nx, ny})) continue;
                    seen.insert({nx, ny});
                    todo.push({nx, ny});
                }
                if ((int)seen.size() >= LIMIT) return -1;
            }
            return 0;
        };
        pair<int, int> s = {source[0], source[1]}, t = {target[0], target[1]};
        int first = reach(s, t);
        if (first == 1) return true;
        if (first == 0) return false;
        return reach(t, s) != 0;
    }
};
