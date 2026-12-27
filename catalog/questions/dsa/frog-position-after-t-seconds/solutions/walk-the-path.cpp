#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    double frogPosition(int n, vector<vector<int>>& edges, int t, int target) {
        vector<vector<int>> adj(n + 1);
        for (auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
        }
        // Root the tree at vertex 1 and record each vertex's parent.
        vector<int> parent(n + 1, -1);
        vector<bool> seen(n + 1, false);
        seen[1] = true;
        vector<int> todo = {1};
        while (!todo.empty()) {
            int v = todo.back();
            todo.pop_back();
            for (int w : adj[v]) {
                if (!seen[w]) {
                    seen[w] = true;
                    parent[w] = v;
                    todo.push_back(w);
                }
            }
        }
        vector<int> path;
        for (int v = target; v != -1; v = parent[v]) path.push_back(v);
        reverse(path.begin(), path.end());
        int dist = (int)path.size() - 1;
        if (dist > t) return 0.0;
        // Unvisited neighbours of u: every neighbour except the parent, and vertex 1 has no parent.
        auto choices = [&](int u) { return (int)adj[u].size() - (u == 1 ? 0 : 1); };
        // The frog can only reach path[second] at that second.
        double prob = 1.0;
        for (int second = 1; second <= dist; second++) {
            int u = path[second - 1];
            int ways = choices(u);
            prob /= ways;
        }
        int onward = choices(target);
        int spare = t - dist;
        if (spare == 0 || onward == 0) return prob;
        return 0.0;
    }
};
