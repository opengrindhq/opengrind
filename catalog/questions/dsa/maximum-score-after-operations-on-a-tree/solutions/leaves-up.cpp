#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maximumScoreAfterOperations(vector<vector<int>>& edges, vector<int>& values) {
        int n = values.size();
        vector<vector<int>> adj(n);
        for (auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
        }
        // Breadth-first order from the root: every node comes before its children.
        vector<int> parent(n, -1), order = {0}, childCount(n, 0);
        vector<bool> seen(n, false);
        seen[0] = true;
        for (size_t i = 0; i < order.size(); i++) {
            int v = order[i];
            for (int w : adj[v]) {
                if (!seen[w]) {
                    seen[w] = true;
                    parent[w] = v;
                    order.push_back(w);
                }
            }
        }
        vector<long long> childSum(n, 0), keep(n, 0);
        long long total = 0;
        for (int v : values) total += v;
        for (int i = n - 1; i >= 0; i--) {
            int v = order[i];
            keep[v] = (childCount[v] == 0) ? values[v] : min((long long)values[v], childSum[v]);
            if (v != 0) {
                childSum[parent[v]] += keep[v];
                childCount[parent[v]]++;
            }
        }
        return total - keep[0];
    }
};
