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
        vector<bool> removed(n, false);
        vector<int> leaves;
        for (int i = 0; i < n; i++)
            if (deg[i] == 1) leaves.push_back(i);
        while (!leaves.empty()) {
            int u = leaves.back();
            leaves.pop_back();
            removed[u] = true;
            for (int w : adj[u]) {
                if (!removed[w] && --deg[w] == 1) leaves.push_back(w);
            }
        }
        vector<int> dist(n, -1);
        queue<int> q;
        for (int i = 0; i < n; i++) {
            if (!removed[i] && deg[i] >= 2) {
                dist[i] = 0;
                q.push(i);
            }
        }
        while (!q.empty()) {
            int u = q.front();
            q.pop();
            for (int w : adj[u]) {
                if (dist[w] == -1) {
                    dist[w] = dist[u] + 1;
                    q.push(w);
                }
            }
        }
        return dist;
    }
};
