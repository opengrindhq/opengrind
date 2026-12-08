#include <algorithm>
#include <functional>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    long long maximizeSumOfWeights(vector<vector<int>>& edges, int k) {
        int n = (int)edges.size() + 1;
        vector<vector<pair<int, int>>> adj(n);
        for (const auto& e : edges) {
            adj[e[0]].push_back({e[1], e[2]});
            adj[e[1]].push_back({e[0], e[2]});
        }
        // Walk the tree from node 0 without recursion, so a long path cannot overflow the stack.
        vector<int> parent(n, -1), order;
        vector<bool> seen(n, false);
        order.reserve(n);
        vector<int> stack = {0};
        seen[0] = true;
        while (!stack.empty()) {
            int v = stack.back();
            stack.pop_back();
            order.push_back(v);
            for (const auto& p : adj[v]) {
                if (!seen[p.first]) {
                    seen[p.first] = true;
                    parent[p.first] = v;
                    stack.push_back(p.first);
                }
            }
        }
        // freeBest[v]: the parent edge of v is removed. keptBest[v]: it is kept, so v may keep one fewer child edge.
        vector<long long> freeBest(n, 0), keptBest(n, 0);
        for (int idx = n - 1; idx >= 0; idx--) {
            int v = order[idx];
            long long base = 0;
            vector<long long> gains;
            for (const auto& p : adj[v]) {
                int u = p.first;
                if (u == parent[v]) continue;
                base += freeBest[u];
                gains.push_back(keptBest[u] + p.second - freeBest[u]);
            }
            sort(gains.begin(), gains.end(), greater<long long>());
            long long a = base, b = base;
            for (size_t i = 0; i < gains.size() && gains[i] > 0; i++) {
                if ((long long)i < k) a += gains[i];
                if ((long long)i < k - 1) b += gains[i];
            }
            freeBest[v] = a;
            keptBest[v] = b;
        }
        return freeBest[0];
    }
};
