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
        int clearance = 0;
        while (clearance <= highest + 1) {
            vector<int> reached = reach(clearance);
            if (find(reached.begin(), reached.end(), v) != reached.end()) return clearance;
            clearance++;
        }
        return -1;
    }
};
