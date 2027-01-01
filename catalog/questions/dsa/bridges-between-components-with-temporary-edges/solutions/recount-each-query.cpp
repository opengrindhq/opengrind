#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> maxBridgesOnPath(int n, vector<vector<int>>& edges, vector<vector<int>>& queries) {
        vector<int> answers;
        for (auto& q : queries) {
            int A = q[0], B = q[1], C = q[2], D = q[3];
            vector<vector<int>> changed = edges;
            changed.push_back({A, B});
            vector<int> parent, enter, low;
            walk(n, changed, C, parent, enter, low);
            // Follow the walk back from D to C. Any path from C to D crosses the same bridges.
            vector<int> path = {D};
            vector<pair<int, int>> kept;
            int v = D;
            while (v != C) {
                int above = parent[v];
                if (low[v] > enter[above]) kept.push_back({above, v});
                path.push_back(above);
                v = above;
            }
            answers.push_back((int)kept.size());
        }
        return answers;
    }

private:
    // Depth-first walk. enter: when each node is reached. low: the earliest node its part can get back to.
    void walk(int n, vector<vector<int>>& changed, int start, vector<int>& parent, vector<int>& enter,
              vector<int>& low) {
        vector<vector<pair<int, int>>> adj(n);
        for (int idx = 0; idx < (int)changed.size(); idx++) {
            int u = changed[idx][0], v = changed[idx][1];
            adj[u].push_back({v, idx});
            adj[v].push_back({u, idx});
        }
        enter.assign(n, -1);
        low.assign(n, 0);
        parent.assign(n, -1);
        vector<int> parentEdge(n, -1), nextEdge(n, 0);
        enter[start] = 0;
        int timer = 1;
        vector<int> dfs;
        dfs.push_back(start);
        while (!dfs.empty()) {
            int v = dfs.back();
            if (nextEdge[v] < (int)adj[v].size()) {
                auto [to, idx] = adj[v][nextEdge[v]++];
                if (idx == parentEdge[v]) continue;
                if (enter[to] == -1) {
                    parent[to] = v;
                    parentEdge[to] = idx;
                    enter[to] = low[to] = timer++;
                    dfs.push_back(to);
                } else {
                    low[v] = min(low[v], enter[to]);
                }
            } else {
                dfs.pop_back();
                if (parent[v] != -1) low[parent[v]] = min(low[parent[v]], low[v]);
            }
        }
    }
};
