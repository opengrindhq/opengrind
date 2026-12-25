#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int treeDiameter(int n, vector<vector<int>>& edges) {
        vector<vector<int>> adj(n);
        for (auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
        }
        int end = farthest(adj, 0).first;
        auto [far, diameter] = farthest(adj, end);  // a longest path runs from end to far
        return diameter;
    }

private:
    // Breadth-first search from start: the farthest node reached, and its distance.
    pair<int, int> farthest(const vector<vector<int>>& adj, int start) {
        int n = adj.size();
        vector<int> dist(n, -1);
        dist[start] = 0;
        queue<int> q;
        q.push(start);
        int far = start;
        while (!q.empty()) {
            int node = q.front();
            q.pop();
            if (dist[node] > dist[far]) far = node;
            for (int nxt : adj[node]) {
                if (dist[nxt] < 0) {
                    dist[nxt] = dist[node] + 1;
                    q.push(nxt);
                }
            }
        }
        return {far, dist[far]};
    }
};
