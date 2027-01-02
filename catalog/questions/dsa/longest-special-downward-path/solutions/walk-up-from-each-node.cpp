#include <unordered_map>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> longestSpecialPath(vector<vector<int>>& edges, vector<int>& nums) {
        int n = nums.size();
        vector<vector<pair<int, int>>> adj(n);
        for (auto& e : edges) {
            adj[e[0]].push_back({e[1], e[2]});
            adj[e[1]].push_back({e[0], e[2]});
        }
        vector<int> parent(n, -1), order = {0};
        vector<long long> dist(n, 0);  // length from the root down to the node
        for (int i = 0; i < (int)order.size(); i++) {
            int v = order[i];
            for (auto& edge : adj[v]) {
                int u = edge.first;
                if (u != parent[v]) {
                    parent[u] = v;
                    dist[u] = dist[v] + edge.second;
                    order.push_back(u);
                }
            }
        }

        long long bestLen = 0;
        int bestNodes = 1;
        for (int v = 0; v < n; v++) {
            unordered_map<int, int> counts;
            int twice = 0;     // how many values this walk has met twice
            vector<int> path;  // the nodes of the longest special path ending at v, from v up
            int node = v;
            while (node != -1) {
                int value = nums[node];
                int count = ++counts[value];
                if (count == 2) twice++;
                if (count == 3 || twice == 2) break;
                path.push_back(node);
                node = parent[node];
            }
            int top = path.back();
            long long length = dist[v] - dist[top];
            int nodes = path.size();
            if (length > bestLen || (length == bestLen && nodes < bestNodes)) {
                bestLen = length;
                bestNodes = nodes;
            }
        }
        return {(int)bestLen, bestNodes};
    }
};
