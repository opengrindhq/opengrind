#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int mstWeight(int n, vector<vector<int>>& edges) {
        vector<int> parent(n);
        for (int i = 0; i < n; i++) parent[i] = i;
        auto find = [&](int x) {
            while (parent[x] != x) {
                parent[x] = parent[parent[x]];
                x = parent[x];
            }
            return x;
        };
        vector<vector<int>> byWeight = edges;
        sort(byWeight.begin(), byWeight.end(),
             [](const vector<int>& a, const vector<int>& b) { return a[2] < b[2]; });
        int total = 0;
        for (const auto& edge : byWeight) {
            int u = edge[0], v = edge[1], w = edge[2];
            int rootU = find(u), rootV = find(v);
            if (rootU != rootV) {
                parent[rootU] = rootV;
                total += w;
            }
        }
        return total;
    }
};
