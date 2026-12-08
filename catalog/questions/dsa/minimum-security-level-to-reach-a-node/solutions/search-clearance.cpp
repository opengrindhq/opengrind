#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    int minSecurityLevel(int n, vector<vector<int>>& edges, int u, int v) {
        vector<vector<pair<int, int>>> adj(n);
        for (auto& e : edges) adj[e[0]].push_back({e[1], e[2]});
        auto reachable = [&](int clearance) {
            vector<bool> seen(n, false);
            seen[u] = true;
            queue<int> q;
            q.push(u);
            while (!q.empty()) {
                int x = q.front();
                q.pop();
                if (x == v) return true;
                for (auto [y, level] : adj[x]) {
                    if (level < clearance && !seen[y]) {
                        seen[y] = true;
                        q.push(y);
                    }
                }
            }
            return false;
        };
        int hi = 1000000001, lo = 0;
        if (!reachable(hi)) return -1;
        while (lo < hi) {
            int mid = lo + (hi - lo) / 2;
            if (reachable(mid)) hi = mid;
            else lo = mid + 1;
        }
        return lo;
    }
};
