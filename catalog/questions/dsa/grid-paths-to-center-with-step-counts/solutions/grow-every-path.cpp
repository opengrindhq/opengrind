#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int countCenterPaths(vector<vector<int>>& grid) {
        int n = grid.size(), mid = n / 2;
        vector<vector<pair<int, int>>> paths = {
            {{0, 0}}, {{0, n - 1}}, {{n - 1, 0}}, {{n - 1, n - 1}}};
        int total = 0;
        while (!paths.empty()) {
            vector<vector<pair<int, int>>> longer;
            for (auto& path : paths) {
                int r = path.back().first, c = path.back().second;
                if (r == mid && c == mid) {
                    total++;
                    continue;
                }
                int power = grid[r][c];
                if (power == 0) continue;
                int landings[4][2] = {{r + power, c}, {r - power, c}, {r, c + power}, {r, c - power}};
                for (auto& landing : landings) {
                    int nr = landing[0], nc = landing[1];
                    if (nr < 0 || nr >= n || nc < 0 || nc >= n) continue;
                    pair<int, int> next(nr, nc);
                    if (find(path.begin(), path.end(), next) != path.end()) continue;
                    longer.push_back(path);
                    longer.back().push_back(next);
                }
            }
            paths = longer;
        }
        return total;
    }
};
