#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int earliestArrival(int n, vector<vector<int>>& channels, int source, int dest) {
        const int inf = INT_MAX;
        vector<int> arrive(n, inf);
        arrive[source] = 0;
        bool changed = true;
        while (changed) {
            changed = false;
            for (auto& c : channels) {
                int a = c[0], b = c[1], t = c[2];
                for (int side = 0; side < 2; side++) {
                    int u = side == 0 ? a : b;
                    int v = side == 0 ? b : a;
                    if (arrive[u] == inf) continue;
                    int when = max(arrive[u], t);
                    if (when < arrive[v]) {
                        arrive[v] = when;
                        changed = true;
                    }
                }
            }
        }
        return arrive[dest] < inf ? arrive[dest] : -1;
    }
};
