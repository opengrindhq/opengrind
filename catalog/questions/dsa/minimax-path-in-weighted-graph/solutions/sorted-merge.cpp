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
        vector<vector<int>> sorted_edges = edges;
        sort(sorted_edges.begin(), sorted_edges.end(),
             [](const vector<int>& p, const vector<int>& q) { return p[2] < q[2]; });
        for (const vector<int>& e : sorted_edges) {
            int ra = root(e[0]);
            int rb = root(e[1]);
            if (ra != rb) parent[ra] = rb;
            if (root(source) == root(target)) return e[2];
        }
        return -1;
    }
};
