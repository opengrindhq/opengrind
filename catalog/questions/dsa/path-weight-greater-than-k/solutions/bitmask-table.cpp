#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    bool hasLongPath(int n, vector<vector<int>>& edges, int s, int k) {
        vector<vector<int>> weight(n, vector<int>(n, -1));
        for (auto& e : edges) {
            weight[e[0]][e[1]] = e[2];
            weight[e[1]][e[0]] = e[2];
        }
        int full = 1 << n;
        vector<vector<int>> best(full, vector<int>(n, -1));
        best[1 << s][s] = 0;
        int longest = 0;
        for (int mask = 0; mask < full; mask++) {
            for (int v = 0; v < n; v++) {
                if (best[mask][v] < 0) continue;
                int here = best[mask][v];
                for (int u = 0; u < n; u++) {
                    if (weight[v][u] < 0 || ((mask >> u) & 1)) continue;
                    int length = weight[v][u];
                    int nxt = mask | (1 << u);
                    int reached = here + length;
                    best[nxt][u] = max(best[nxt][u], reached);
                    longest = max(longest, reached);
                }
            }
        }
        return longest > k;
    }
};
