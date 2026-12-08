#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int longestPathAfterOneOperation(vector<vector<int>>& firstEdges, vector<vector<int>>& secondEdges) {
        return treeDiameter(firstEdges) + treeDiameter(secondEdges) + 1;
    }

private:
    pair<int, int> farthest(const vector<vector<int>>& adj, int start) {
        vector<int> dist(adj.size(), -1);
        dist[start] = 0;
        vector<int> stack = {start};
        int far = start;
        while (!stack.empty()) {
            int u = stack.back();
            stack.pop_back();
            for (int v : adj[u]) {
                if (dist[v] < 0) {
                    dist[v] = dist[u] + 1;
                    stack.push_back(v);
                    if (dist[v] > dist[far]) far = v;
                }
            }
        }
        return {far, dist[far]};
    }

    int treeDiameter(vector<vector<int>>& edges) {
        int n = (int)edges.size() + 1;
        vector<vector<int>> adj(n);
        for (auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
        }
        int end = farthest(adj, 0).first;
        return farthest(adj, end).second;
    }
};
