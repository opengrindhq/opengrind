#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int countPaths(vector<vector<int>>& grid) {
        const int di[4] = {-1, 1, 0, 0};
        const int dj[4] = {0, 0, -1, 1};
        int m = grid.size(), n = grid[0].size();
        vector<vector<long long>> starts(m, vector<long long>(n, 0));  // paths that start at each cell
        vector<vector<long long>> walked(m, vector<long long>(n, 0));  // times each cell is walked onto
        long long total = 0;
        for (int si = 0; si < m; si++) {
            for (int sj = 0; sj < n; sj++) {
                // Walk every increasing path that starts here, one cell at a time.
                long long found = 0;
                vector<pair<int, int>> stack = {{si, sj}};
                while (!stack.empty()) {
                    int i = stack.back().first, j = stack.back().second;
                    stack.pop_back();
                    found++;  // one more path, ending on this cell
                    walked[i][j]++;
                    for (int k = 0; k < 4; k++) {
                        int a = i + di[k], b = j + dj[k];
                        if (a >= 0 && a < m && b >= 0 && b < n && grid[a][b] > grid[i][j]) stack.push_back({a, b});
                    }
                }
                total += found;
                starts[si][sj] = found;
            }
        }
        return (int) (total % 1000000007LL);
    }
};
