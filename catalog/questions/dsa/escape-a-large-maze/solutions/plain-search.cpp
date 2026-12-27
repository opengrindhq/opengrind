#include <queue>
#include <set>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    bool isEscapePossible(vector<vector<int>>& blocked, vector<int>& source, vector<int>& target) {
        const int SIZE = 1000000;
        set<pair<int, int>> walls;
        for (auto& cell : blocked) walls.insert({cell[0], cell[1]});
        pair<int, int> start = {source[0], source[1]}, goal = {target[0], target[1]};
        set<pair<int, int>> seen = {start};
        queue<pair<int, int>> todo;
        todo.push(start);
        const int dx[4] = {1, -1, 0, 0}, dy[4] = {0, 0, 1, -1};
        while (!todo.empty()) {
            auto [x, y] = todo.front();
            todo.pop();
            if (make_pair(x, y) == goal) return true;
            for (int d = 0; d < 4; d++) {
                int nx = x + dx[d], ny = y + dy[d];
                if (nx < 0 || ny < 0 || nx >= SIZE || ny >= SIZE) continue;
                if (walls.count({nx, ny}) || seen.count({nx, ny})) continue;
                seen.insert({nx, ny});
                todo.push({nx, ny});
            }
        }
        return false;
    }
};
