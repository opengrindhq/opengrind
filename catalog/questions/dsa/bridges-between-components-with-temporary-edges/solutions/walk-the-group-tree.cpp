#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> maxBridgesOnPath(int n, vector<vector<int>>& edges, vector<vector<int>>& queries) {
        vector<vector<int>> adj(n);
        for (auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
        }

        // Depth-first walk from node 0. enter: when each node is reached.
        // low: the earliest node its part can get back to.
        vector<int> enter(n, -1), low(n, 0), parent(n, -1), nextEdge(n, 0);
        vector<int> order, dfs;
        order.push_back(0);
        dfs.push_back(0);
        enter[0] = 0;
        while (!dfs.empty()) {
            int v = dfs.back();
            if (nextEdge[v] < (int)adj[v].size()) {
                int to = adj[v][nextEdge[v]++];
                if (to == parent[v]) continue;
                if (enter[to] == -1) {
                    parent[to] = v;
                    enter[to] = low[to] = (int)order.size();
                    dfs.push_back(to);
                    order.push_back(to);
                } else {
                    low[v] = min(low[v], enter[to]);
                }
            } else {
                dfs.pop_back();
                if (parent[v] != -1) low[parent[v]] = min(low[parent[v]], low[v]);
            }
        }

        // A node entered by a bridge starts a new group. Any other node joins the group of the node above it.
        // A group is named by its first node. up: the group above it. depth: how many bridges lie between it and the root.
        vector<int> group(n, -1), up(n, 0), depth(n, 0);
        group[0] = 0;
        for (size_t i = 1; i < order.size(); i++) {
            int v = order[i];
            int above = parent[v];
            if (low[v] > enter[above]) {
                group[v] = v;
                up[v] = group[above];
                depth[v] = depth[up[v]] + 1;
            } else {
                group[v] = group[above];
            }
        }

        // The bridges between groups x and y, each as its lower and upper group.
        auto climb = [&](int x, int y) {
            vector<pair<int, int>> route;
            while (x != y) {
                if (depth[x] < depth[y]) swap(x, y);
                route.push_back({x, up[x]});
                x = up[x];
            }
            return route;
        };

        vector<int> closedBy(n, -1);
        vector<int> answers;
        for (int i = 0; i < (int)queries.size(); i++) {
            int A = queries[i][0], B = queries[i][1], C = queries[i][2], D = queries[i][3];
            auto closed = climb(group[A], group[B]);
            for (auto& bridge : closed) closedBy[bridge.first] = i;
            auto route = climb(group[C], group[D]);
            vector<pair<int, int>> kept;
            for (auto& bridge : route)
                if (closedBy[bridge.first] != i) kept.push_back(bridge);
            answers.push_back((int)kept.size());
        }
        return answers;
    }
};
