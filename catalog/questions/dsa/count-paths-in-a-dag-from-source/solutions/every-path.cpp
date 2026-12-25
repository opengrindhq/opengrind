#include <vector>
using namespace std;

class Solution {
    vector<vector<int>> adj;
    long long total = 0;

    void walk(int v) {
        total++;
        for (int w : adj[v]) walk(w);
    }

public:
    int countPaths(int n, vector<vector<int>>& edges, int source) {
        adj.assign(n + 1, {});
        for (auto& e : edges) adj[e[0]].push_back(e[1]);
        total = 0;
        walk(source);
        return (int)(total % 1000000007LL);
    }
};
