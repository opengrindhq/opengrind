#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minFlips(vector<vector<int>>& grid) {
        int m = grid.size(), n = grid[0].size();
        const int INF = 1000000000;
        // cheapest[r]: fewest flips so far, when the 1s counted so far leave remainder r modulo 4.
        vector<int> cheapest = {0, INF, INF, INF};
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
                // Setting the group to 0 flips its ones; setting it to 1 flips its zeros.
                int costs[2] = {ones, zeros};
                vector<int> nxt(4, INF);
                for (int r = 0; r < 4; r++) {
                    if (cheapest[r] >= INF) {
                        continue;
                    }
                    for (int value = 0; value < 2; value++) {
                        int t = (r + size * value) % 4;
                        nxt[t] = min(nxt[t], cheapest[r] + costs[value]);
                    }
                }
                cheapest = nxt;
            }
        }
        return cheapest[0];
    }
};
