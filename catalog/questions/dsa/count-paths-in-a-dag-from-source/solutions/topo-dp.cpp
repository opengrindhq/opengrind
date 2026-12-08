#include <vector>
using namespace std;

class Solution {
public:
    int countPaths(int n, vector<vector<int>>& edges, int source) {
        const long long MOD = 1000000007LL;
        vector<vector<int>> adj(n + 1);
        vector<int> indeg(n + 1, 0);
        for (auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            indeg[e[1]]++;
        }
        vector<int> order;
        for (int v = 1; v <= n; v++)
            if (indeg[v] == 0) order.push_back(v);
        for (size_t i = 0; i < order.size(); i++) {
            int v = order[i];
            for (int w : adj[v])
                if (--indeg[w] == 0) order.push_back(w);
        }
        vector<long long> ways(n + 1, 0);
        ways[source] = 1;
        for (int v : order) {
            if (ways[v] == 0) continue;
            for (int w : adj[v]) ways[w] = (ways[w] + ways[v]) % MOD;
        }
        long long total = 0;
        for (int v = 1; v <= n; v++) total = (total + ways[v]) % MOD;
        return (int)total;
    }
};
