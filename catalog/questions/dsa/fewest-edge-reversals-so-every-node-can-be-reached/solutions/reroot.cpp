#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> minEdgeReversals(int n, vector<vector<int>>& edges) {
        // Each road is stored at both ends: +1 when walking along it, -1 when walking against it.
        vector<vector<pair<int, int>>> adj(n);
        for (auto& e : edges) {
            adj[e[0]].push_back({e[1], 1});
            adj[e[1]].push_back({e[0], -1});
        }
        // Walk the tree from node 0 and count the roads that point toward it.
        vector<int> parent(n, -1), delta(n, 0), order;
        vector<bool> visited(n, false);
        visited[0] = true;
        order.push_back(0);
        int base = 0;
        for (size_t i = 0; i < order.size(); i++) {
            int x = order[i];
            for (auto& p : adj[x]) {
                int y = p.first, d = p.second;
                if (!visited[y]) {
                    visited[y] = true;
                    parent[y] = x;
                    delta[y] = d;
                    order.push_back(y);
                    if (d == -1) base++;
                }
            }
        }
        // Moving the start across one road changes the count by exactly one.
        vector<int> answer(n, 0);
        answer[0] = base;
        for (size_t i = 1; i < order.size(); i++) {
            int child = order[i];
            int p = parent[child];
            answer[child] = answer[p] + delta[child];
        }
        return answer;
    }
};
