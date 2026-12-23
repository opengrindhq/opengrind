#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int networkDelayTime(vector<vector<int>>& times, int n, int k) {
        const int INF = 1 << 30;
        vector<int> best(n + 1, INF);
        best[k] = 0;
        // Some fastest route has at most n - 1 links, so n - 1 passes over every link are enough.
        for (int passes = 1; passes < n; passes++) {
            bool changed = false;
            for (auto& link : times) {
                int u = link[0], v = link[1], w = link[2];
                int arrival = best[u] + w;
                if (arrival < best[v]) {
                    best[v] = arrival;
                    changed = true;
                }
            }
            if (!changed) break;
        }
        int worst = *max_element(best.begin() + 1, best.end());
        return worst == INF ? -1 : worst;
    }
};
