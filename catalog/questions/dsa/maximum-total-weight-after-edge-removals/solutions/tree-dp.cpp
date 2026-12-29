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
            int node = stack.back();
            stack.pop_back();
            order.push_back(node);
            for (const auto& p : adj[node]) {
                if (!seen[p.first]) {
                    seen[p.first] = true;
                    parent[p.first] = node;
                    stack.push_back(p.first);
                }
            }
        }
        // removed[v]: best total in v's part of the tree when the edge to its parent is removed.
        // kept[v]: the same, when the edge to its parent is kept, so v has one slot fewer for its child edges.
        vector<long long> removed(n, 0), kept(n, 0);
        for (int idx = n - 1; idx >= 0; idx--) {
            int v = order[idx];
            long long base = 0;
            vector<long long> gains;
            for (const auto& p : adj[v]) {
                int u = p.first, w = p.second;
                if (u == parent[v]) continue;
                long long withEdge = kept[u] + w;
                long long withoutEdge = removed[u];
                base += withoutEdge;
                long long gain = withEdge - withoutEdge;
                gains.push_back(gain);
            }
            sort(gains.begin(), gains.end(), greater<long long>());
            long long allSlots = base, oneFewer = base;
            for (size_t i = 0; i < gains.size() && gains[i] > 0; i++) {
                if ((long long)i < k) allSlots += gains[i];
                if ((long long)i < k - 1) oneFewer += gains[i];
            }
            removed[v] = allSlots;
            kept[v] = oneFewer;
        }
        return removed[0];
    }
};
