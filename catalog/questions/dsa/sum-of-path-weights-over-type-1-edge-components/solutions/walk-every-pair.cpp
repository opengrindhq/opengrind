#include <vector>
using namespace std;

class Solution {
public:
    int sumGoodPaths(int n, vector<vector<int>>& edges) {
        const long long MOD = 1000000007LL;
        vector<vector<pair<int, int>>> adj(n + 1);
        for (auto& e : edges) {
            if (e[2] == 1) {
                adj[e[0]].push_back({e[1], e[3]});
                adj[e[1]].push_back({e[0], e[3]});
            }
        }
        long long total = 0;
        for (int s = 1; s <= n; s++) {
            vector<int> dist(n + 1, -1);  // -1: not reached by type 1 edges
            dist[s] = 0;
            vector<int> stack = {s};
            while (!stack.empty()) {
                int x = stack.back();
                stack.pop_back();
                for (auto& edge : adj[x]) {
                    int y = edge.first;
                    if (dist[y] < 0) {
                        dist[y] = dist[x] + edge.second;
                        stack.push_back(y);
                    }
                }
            }
            long long added = 0;
            for (int t = s + 1; t <= n; t++) {  // only larger numbers, so each pair counts once
                if (dist[t] >= 0) added += dist[t];
            }
            total += added;
        }
        return (int)(total % MOD);
    }
};
