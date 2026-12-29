#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minMaxPath(int n, vector<vector<int>>& edges, int source, int target) {
        vector<int> parent(n);
        for (int i = 0; i < n; i++) parent[i] = i;
        auto root = [&](int x) {
            while (parent[x] != x) {
                parent[x] = parent[parent[x]];
                x = parent[x];
            }
            return x;
        };
        vector<vector<int>> ordered = edges;
        sort(ordered.begin(), ordered.end(),
             [](const vector<int>& p, const vector<int>& q) { return p[2] < q[2]; });
        for (const vector<int>& e : ordered) {
            int a = e[0], b = e[1], w = e[2];
            int rootA = root(a), rootB = root(b);
            if (rootA != rootB) parent[rootA] = rootB;
            int rootSource = root(source), rootTarget = root(target);
            if (rootSource == rootTarget) return w;
        }
        return -1;
    }
};
