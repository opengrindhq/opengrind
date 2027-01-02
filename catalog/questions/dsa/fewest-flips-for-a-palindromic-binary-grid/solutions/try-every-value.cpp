#include <algorithm>
#include <vector>
using namespace std;

class Solution {
    static const int INF = 1000000000;
    struct Group {
        int size, ones, zeros;
    };
    vector<Group> groups;

    // Fewest flips for group g and the groups after it, when the groups before it hold `total` 1s.
    int fewest(size_t g, int total) {
        if (g == groups.size()) {
            return total % 4 == 0 ? 0 : INF;
        }
        Group group = groups[g];
        int best = INF;
        for (int value = 0; value < 2; value++) {
            // Setting the group to 0 flips its ones; setting it to 1 flips its zeros.
            int cost = value == 0 ? group.ones : group.zeros;
            int withGroup = total + group.size * value;
            int after = fewest(g + 1, withGroup);
            int flips = after == INF ? INF : cost + after;
            best = min(best, flips);
        }
        return best;
    }

public:
    int minFlips(vector<vector<int>>& grid) {
        int m = grid.size(), n = grid[0].size();
        // Each group is the cells tied together by the row and column mirrors. Visit one cell per group.
        groups.clear();
        for (int i = 0; i < (m + 1) / 2; i++) {
            int mirrorRow = m - 1 - i;
            vector<int> rows = {i};
            if (mirrorRow != i) {
                rows.push_back(mirrorRow);
            }
            for (int j = 0; j < (n + 1) / 2; j++) {
                int mirrorCol = n - 1 - j;
                vector<int> cols = {j};
                if (mirrorCol != j) {
                    cols.push_back(mirrorCol);
                }
                int size = rows.size() * cols.size();
                int ones = 0;
                for (int r : rows) {
                    for (int c : cols) {
                        ones += grid[r][c];
                    }
                }
                int zeros = size - ones;
                groups.push_back({size, ones, zeros});
            }
        }
        return fewest(0, 0);
    }
};
