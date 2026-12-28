#include <algorithm>
#include <queue>
#include <tuple>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> highestRankedKItems(vector<vector<int>>& grid, vector<int>& pricing, vector<int>& start, int k) {
        int m = grid.size(), n = grid[0].size();
        int low = pricing[0], high = pricing[1];
        vector<vector<int>> dist(m, vector<int>(n, -1));
        dist[start[0]][start[1]] = 0;
        queue<pair<int, int>> q;
        q.push({start[0], start[1]});
        vector<tuple<int, int, int, int>> found;
        const int dr[4] = {-1, 1, 0, 0};
        const int dc[4] = {0, 0, -1, 1};
        while (!q.empty()) {
            pair<int, int> cell = q.front();
            q.pop();
            int r = cell.first, c = cell.second;
            int steps = dist[r][c];
            int price = grid[r][c];
            if (price >= low && price <= high) found.push_back(make_tuple(steps, price, r, c));
            for (int d = 0; d < 4; d++) {
                int nr = r + dr[d], nc = c + dc[d];
                if (nr >= 0 && nr < m && nc >= 0 && nc < n && grid[nr][nc] != 0 && dist[nr][nc] < 0) {
                    dist[nr][nc] = steps + 1;
                    q.push({nr, nc});
                }
            }
        }
        sort(found.begin(), found.end());
        vector<vector<int>> result;
        for (int i = 0; i < (int)found.size() && i < k; i++) {
            int row = get<2>(found[i]), col = get<3>(found[i]);
            result.push_back({row, col});
        }
        return result;
    }
};
