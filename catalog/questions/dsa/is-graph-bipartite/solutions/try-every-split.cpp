#include <cmath>
#include <vector>
using namespace std;

class Solution {
public:
    bool isBipartite(vector<vector<int>>& graph) {
        int n = graph.size();
        // 100 nodes make more splits than a 64-bit integer can count, so the count is a double.
        double splits = pow(2.0, n);
        // Bit i of the mask says which group node i is in; try every assignment of the groups.
        for (unsigned long long mask = 0; mask < splits; mask++) {
            vector<int> group(n, 0);
            for (int i = 0; i < n && i < 64; i++) {
                group[i] = (mask >> i) & 1;
            }
            // The first link found with both ends in one group, if there is one.
            vector<int> clash;
            for (int u = 0; u < n && clash.empty(); u++) {
                for (int v : graph[u]) {
                    if (group[u] == group[v]) {
                        clash = {u, v};
                        break;
                    }
                }
            }
            if (clash.empty()) {
                return true;
            }
        }
        return false;
    }
};
