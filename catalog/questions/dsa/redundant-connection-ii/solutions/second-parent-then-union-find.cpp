#include <functional>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findRedundantDirectedConnection(vector<vector<int>>& edges) {
        int n = edges.size();
        vector<int> parentOf(n + 1, 0);
        vector<int> first, second;
        bool hasDoubleParent = false;
        for (auto& e : edges) {
            int u = e[0], v = e[1];
            if (parentOf[v] != 0) {
                // v has two parent edges: the earlier one and this one.
                first = {parentOf[v], v};
                second = {u, v};
                hasDoubleParent = true;
            } else {
                parentOf[v] = u;
            }
        }

        vector<int> group(n + 1);
        for (int i = 0; i <= n; i++) {
            group[i] = i;
        }
        function<int(int)> find = [&](int x) {
            while (group[x] != x) {
                group[x] = group[group[x]];
                x = group[x];
            }
            return x;
        };

        for (auto& e : edges) {
            int u = e[0], v = e[1];
            bool skipped = hasDoubleParent && u == second[0] && v == second[1];
            if (skipped) {
                continue;
            }
            int rootU = find(u), rootV = find(v);
            if (rootU == rootV) {
                // A loop. If some node had two parents, the loop must go through the earlier of its two edges.
                return hasDoubleParent ? first : e;
            }
            group[rootV] = rootU;
        }
        return second;
    }
};
