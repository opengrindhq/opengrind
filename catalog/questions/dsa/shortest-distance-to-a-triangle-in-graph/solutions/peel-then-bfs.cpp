#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> triangleDistances(int n, vector<vector<int>>& edges) {
        vector<vector<int>> adj(n);
        vector<int> deg(n, 0);
        for (auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
            deg[e[0]]++;
            deg[e[1]]++;
        }
        // A leaf has one neighbour, so it can't be on the triangle. Removing it may make a new leaf.
        vector<bool> removed(n, false);
        vector<int> leaves;
        for (int i = 0; i < n; i++)
            if (deg[i] == 1) leaves.push_back(i);
        while (!leaves.empty()) {
            int leaf = leaves.back();
            leaves.pop_back();
            removed[leaf] = true;
            for (int neighbour : adj[leaf]) {
                if (!removed[neighbour]) {
                    deg[neighbour]--;
                    if (deg[neighbour] == 1) leaves.push_back(neighbour);
                }
            }
        }
        // A node that never had an edge is still here too, so ask for two neighbours.
        vector<int> triangle;
        for (int i = 0; i < n; i++)
            if (!removed[i] && deg[i] >= 2) triangle.push_back(i);
        vector<int> dist(n, -1);
        queue<int> queue;
        for (int i : triangle) {
            dist[i] = 0;
            queue.push(i);
        }
        while (!queue.empty()) {
            int node = queue.front();
            queue.pop();
            for (int near : adj[node]) {
                if (dist[near] == -1) {
                    dist[near] = dist[node] + 1;
                    queue.push(near);
                }
            }
        }
        return dist;
    }
};
