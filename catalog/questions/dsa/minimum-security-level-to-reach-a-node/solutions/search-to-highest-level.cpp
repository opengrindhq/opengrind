#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minSecurityLevel(int n, vector<vector<int>>& edges, int u, int v) {
        vector<vector<pair<int, int>>> adj(n);
        int highest = 0;
        for (auto& e : edges) {
            adj[e[0]].push_back({e[1], e[2]});
            highest = max(highest, e[2]);
        }
        auto reach = [&](int limit) {
            vector<bool> seen(n, false);
            seen[u] = true;
            vector<int> queue = {u};
            for (size_t i = 0; i < queue.size(); i++) {
                int x = queue[i];
                for (auto [y, level] : adj[x]) {
                    if (level < limit && !seen[y]) {
                        seen[y] = true;
                        queue.push_back(y);
                    }
                }
            }
            return queue;
        };
        auto has = [&](const vector<int>& reached) {
            return find(reached.begin(), reached.end(), v) != reached.end();
        };
        int lo = 0, hi = highest + 1;
        if (!has(reach(hi))) return -1;
        while (lo < hi) {
            int mid = lo + (hi - lo) / 2;
            vector<int> reached = reach(mid);
            if (has(reached)) hi = mid;
            else lo = mid + 1;
        }
        return lo;
    }
};
