#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findMinHeightTrees(int n, vector<vector<int>>& edges) {
        vector<vector<int>> adj(n);
        for (auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
        }

        vector<int> heights;
        for (int root = 0; root < n; root++) {
            // Walk outward from this root, so nodes join `order` from nearest to farthest.
            vector<int> depth(n, -1);
            depth[root] = 0;
            vector<int> order = {root};
            for (size_t i = 0; i < order.size(); i++) {
                int node = order[i];
                for (int neighbour : adj[node]) {
                    if (depth[neighbour] == -1) {
                        depth[neighbour] = depth[node] + 1;
                        order.push_back(neighbour);
                    }
                }
            }
            int far = order.back();
            int height = depth[far];
            heights.push_back(height);
        }

        int best = *min_element(heights.begin(), heights.end());
        vector<int> roots;
        for (int root = 0; root < n; root++)
            if (heights[root] == best) roots.push_back(root);
        return roots;
    }
};
