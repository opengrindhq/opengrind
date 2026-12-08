#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumVertexCover(int n, vector<vector<int>>& edges) {
        adj.assign(n, 0);
        for (auto& e : edges) {
            adj[e[0] - 1] |= 1LL << (e[1] - 1);
            adj[e[1] - 1] |= 1LL << (e[0] - 1);
        }
        return solve((1LL << n) - 1);
    }

private:
    vector<long long> adj;

    int solve(long long mask) {
        int bestV = -1, bestD = 0;
        for (int v = 0; v < (int)adj.size(); v++) {
            if (!((mask >> v) & 1)) continue;
            long long nb = adj[v] & mask;
            int d = __builtin_popcountll(nb);
            if (d == 1) return 1 + solve(mask & ~nb);
            if (d > bestD) { bestD = d; bestV = v; }
        }
        if (bestD == 0) return 0;
        long long nb = adj[bestV] & mask;
        int takeV = 1 + solve(mask & ~(1LL << bestV));
        int takeN = __builtin_popcountll(nb) + solve(mask & ~nb & ~(1LL << bestV));
        return min(takeV, takeN);
    }
};
