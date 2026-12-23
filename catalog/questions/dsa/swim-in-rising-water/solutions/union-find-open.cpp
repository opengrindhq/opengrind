#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    int swimInWater(vector<vector<int>>& grid) {
        int n = grid.size();
        vector<int> where(n * n);
        for (int r = 0; r < n; r++) {
            for (int c = 0; c < n; c++) {
                where[grid[r][c]] = r * n + c;
            }
        }
        vector<int> parent(n * n);
        iota(parent.begin(), parent.end(), 0);
        auto find = [&](int x) {
            while (parent[x] != x) {
                parent[x] = parent[parent[x]];
                x = parent[x];
            }
            return x;
        };
        vector<bool> opened(n * n, false);
        int goal = n * n - 1;
        const int dr[] = {1, -1, 0, 0};
        const int dc[] = {0, 0, 1, -1};
        for (int t = 0; t < n * n; t++) {
            int cell = where[t];
            int r = cell / n, c = cell % n;
            opened[cell] = true;
            vector<int> joined; // heights of the open neighbours this cell links to
            for (int k = 0; k < 4; k++) {
                int nr = r + dr[k], nc = c + dc[k];
                if (nr >= 0 && nr < n && nc >= 0 && nc < n && opened[nr * n + nc]) {
                    parent[find(cell)] = find(nr * n + nc);
                    joined.push_back(grid[nr][nc]);
                }
            }
            int startGroup = find(0), finishGroup = find(goal);
            if (startGroup == finishGroup) {
                return t;
            }
        }
        return -1;
    }
};
