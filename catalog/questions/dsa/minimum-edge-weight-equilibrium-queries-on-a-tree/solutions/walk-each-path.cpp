#include <array>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> minOperationsQueries(int n, vector<vector<int>>& edges, vector<vector<int>>& queries) {
        vector<vector<pair<int, int>>> adj(n);
        for (auto& e : edges) {
            adj[e[0]].push_back({e[1], e[2]});
            adj[e[1]].push_back({e[0], e[2]});
        }
        vector<int> depth(n, 0), parent(n, 0), order;
        vector<int> weight(n, 0);  // weight[v] is the weight of the edge from v up to its parent
        vector<char> seen(n, 0);
        seen[0] = 1;
        order.push_back(0);
        for (size_t i = 0; i < order.size(); i++) {
            int v = order[i];
            for (auto [u, w] : adj[v]) {
                if (seen[u]) continue;
                seen[u] = 1;
                parent[u] = v;
                weight[u] = w;
                depth[u] = depth[v] + 1;
                order.push_back(u);
            }
        }

        vector<int> answers;
        for (auto& q : queries) {
            int x = q[0], y = q[1];
            vector<int> path;  // the lower end of each edge passed
            array<int, 27> counts{};
            int kept = 0;  // the most common weight so far
            int changes = 0;
            while (x != y) {
                int node;
                if (depth[x] >= depth[y]) {
                    node = x;
                    x = parent[x];
                } else {
                    node = y;
                    y = parent[y];
                }
                path.push_back(node);
                int w = weight[node];
                counts[w]++;
                if (counts[w] > counts[kept]) kept = w;
                changes = (int)path.size() - counts[kept];
            }
            answers.push_back(changes);
        }
        return answers;
    }
};
