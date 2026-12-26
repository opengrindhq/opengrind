#include <algorithm>
#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    int countWithinK(int n, vector<vector<int>>& edges, int k, vector<int>& marked) {
        vector<vector<int>> adj(n);
        for (auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
        }
        auto distances = [&](int source) {
            vector<int> dist(n, -1);
            dist[source] = 0;
            queue<int> q;
            q.push(source);
            while (!q.empty()) {
                int node = q.front();
                q.pop();
                for (int nxt : adj[node]) {
                    if (dist[nxt] < 0) {
                        dist[nxt] = dist[node] + 1;
                        q.push(nxt);
                    }
                }
            }
            return dist;
        };
        vector<int> worst(n, 0);
        for (int source : marked) {
            vector<int> dist = distances(source);
            for (int v = 0; v < n; v++) {
                worst[v] = max(worst[v], dist[v]);
            }
        }
        int count = 0;
        for (int v = 0; v < n; v++) {
            if (worst[v] < k) count++;
        }
        return count;
    }
};
