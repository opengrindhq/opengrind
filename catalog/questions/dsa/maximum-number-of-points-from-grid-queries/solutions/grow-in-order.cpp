#include <algorithm>
#include <functional>
#include <numeric>
#include <queue>
#include <tuple>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> maxPoints(vector<vector<int>>& grid, vector<int>& queries) {
        int rows = grid.size(), cols = grid[0].size();
        vector<int> order(queries.size());
        iota(order.begin(), order.end(), 0);
        sort(order.begin(), order.end(), [&](int a, int b) { return queries[a] < queries[b]; });
        vector<int> answer(queries.size(), 0);
        vector<vector<bool>> seen(rows, vector<bool>(cols, false));
        using Cell = tuple<int, int, int>;
        priority_queue<Cell, vector<Cell>, greater<Cell>> edge;
        seen[0][0] = true;
        edge.push(make_tuple(grid[0][0], 0, 0));
        int dr[] = {1, -1, 0, 0};
        int dc[] = {0, 0, 1, -1};
        int collected = 0;
        for (int i : order) {
            while (!edge.empty() && get<0>(edge.top()) < queries[i]) {
                Cell cell = edge.top();
                edge.pop();
                collected++;
                int r = get<1>(cell), c = get<2>(cell);
                for (int k = 0; k < 4; k++) {
                    int nr = r + dr[k], nc = c + dc[k];
                    if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && !seen[nr][nc]) {
                        seen[nr][nc] = true;
                        edge.push(make_tuple(grid[nr][nc], nr, nc));
                    }
                }
            }
            answer[i] = collected;
        }
        return answer;
    }
};
