#include <algorithm>
#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    int countOddWeightWays(int n, vector<vector<int>>& edges) {
        const long long MOD = 1000000007LL;
        vector<vector<int>> adj(n + 1);
        for (auto& edge : edges) {
            adj[edge[0]].push_back(edge[1]);
            adj[edge[1]].push_back(edge[0]);
        }
        vector<int> depth(n + 1, -1);
        depth[1] = 0;
        queue<int> pending;
        pending.push(1);
        int deepest = 0;
        while (!pending.empty()) {
            int node = pending.front();
            pending.pop();
            deepest = max(deepest, depth[node]);
            for (int nxt : adj[node]) {
                if (depth[nxt] < 0) {
                    depth[nxt] = depth[node] + 1;
                    pending.push(nxt);
                }
            }
        }
        long long ans = 1, base = 2;
        int steps = deepest - 1;
        while (steps > 0) {
            if (steps & 1) ans = ans * base % MOD;
            base = base * base % MOD;
            steps >>= 1;
        }
        return (int)ans;
    }
};
