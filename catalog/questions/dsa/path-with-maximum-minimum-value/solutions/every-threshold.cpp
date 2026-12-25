#include <algorithm>
#include <functional>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumMinimumPath(vector<vector<int>>& grid) {
        int m = grid.size(), n = grid[0].size();
        vector<int> values;
        for (vector<int>& row : grid)
            for (int v : row) values.push_back(v);
        sort(values.begin(), values.end(), greater<int>());
        values.erase(unique(values.begin(), values.end()), values.end());

        const int dx[4] = {1, -1, 0, 0};
        const int dy[4] = {0, 0, 1, -1};
        for (int score : values) {
            if (grid[0][0] < score) continue;
            vector<vector<bool>> reached(m, vector<bool>(n, false));
            vector<pair<int, int>> todo;
            reached[0][0] = true;
            todo.push_back(make_pair(0, 0));
            while (!todo.empty()) {
                pair<int, int> cell = todo.back();
                todo.pop_back();
                int i = cell.first, j = cell.second;
                if (i == m - 1 && j == n - 1) return score;
                for (int d = 0; d < 4; d++) {
                    int x = i + dx[d], y = j + dy[d];
                    if (x >= 0 && x < m && y >= 0 && y < n && !reached[x][y] && grid[x][y] >= score) {
                        reached[x][y] = true;
                        todo.push_back(make_pair(x, y));
                    }
                }
            }
        }
        return -1;
    }
};
