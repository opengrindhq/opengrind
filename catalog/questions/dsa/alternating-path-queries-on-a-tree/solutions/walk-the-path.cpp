#include <vector>
using namespace std;

class Solution {
public:
    vector<bool> alternatingPathQueries(vector<int>& heights, vector<int>& edges, vector<int>& queries) {
        int n = heights.size();
        vector<vector<int>> adj(n);
        for (size_t i = 0; i < edges.size(); i += 2) {
            adj[edges[i]].push_back(edges[i + 1]);
            adj[edges[i + 1]].push_back(edges[i]);
        }

        // Root the tree at city 0, so every other city has one parent to climb to.
        vector<int> parent(n, -1), depth(n, 0), order{0};
        for (size_t k = 0; k < order.size(); k++) {
            int v = order[k];
            for (int w : adj[v]) {
                if (w != parent[v]) {
                    parent[w] = v;
                    depth[w] = depth[v] + 1;
                    order.push_back(w);
                }
            }
        }

        vector<bool> answers;
        for (size_t q = 0; q < queries.size(); q += 3) {
            int kind = queries[q], x = queries[q + 1], y = queries[q + 2];
            if (kind == 1) {
                heights[x] = y;
                continue;
            }
            // Climb from both ends, always from the deeper one, until they meet.
            vector<int> front{x}, back;
            while (x != y) {
                if (depth[x] >= depth[y]) {
                    x = parent[x];
                    front.push_back(x);
                } else {
                    back.push_back(y);
                    y = parent[y];
                }
            }
            // back was collected from the far end, so turn it round.
            vector<int> path = front;
            path.insert(path.end(), back.rbegin(), back.rend());
            bool ok = true;
            int last = 0;
            for (size_t i = 1; i < path.size(); i++) {
                int prev = path[i - 1], here = path[i];
                int step = (heights[here] > heights[prev]) - (heights[here] < heights[prev]);
                if (step == 0 || step == last) {
                    ok = false;
                    break;
                }
                last = step;
            }
            answers.push_back(ok);
        }
        return answers;
    }
};
