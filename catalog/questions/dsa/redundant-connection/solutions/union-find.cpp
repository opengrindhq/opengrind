#include <vector>
using namespace std;

class Solution {
public:
    int findRoot(vector<int>& parent, int node) {
        while (parent[node] != node) {
            parent[node] = parent[parent[node]];  // halve the path as we go
            node = parent[node];
        }
        return node;
    }

    vector<int> findRedundantConnection(vector<vector<int>>& edges) {
        int n = edges.size();
        vector<int> parent(n + 1);
        for (int i = 0; i <= n; i++) {
            parent[i] = i;
        }
        for (auto& edge : edges) {
            int a = edge[0], b = edge[1];
            int rootA = findRoot(parent, a);
            int rootB = findRoot(parent, b);
            if (rootA == rootB) {
                return edge;
            }
            parent[rootA] = rootB;
        }
        return {};
    }
};
