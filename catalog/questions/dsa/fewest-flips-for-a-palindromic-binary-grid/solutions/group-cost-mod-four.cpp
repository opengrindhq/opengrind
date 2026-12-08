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
            vector<int> rows = {i};
            if (m - 1 - i != i) {
                rows.push_back(m - 1 - i);
            }
            for (int j = 0; j < (n + 1) / 2; j++) {
                vector<int> cols = {j};
                if (n - 1 - j != j) {
                    cols.push_back(n - 1 - j);
                }
                int size = rows.size() * cols.size();
                int ones = 0;
                for (int r : rows) {
                    for (int c : cols) {
                        ones += grid[r][c];
                    }
                }
                // Setting the group to 0 flips its ones; setting it to 1 flips its zeros.
                int costs[2] = {ones, size - ones};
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
