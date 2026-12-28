#include <algorithm>
#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    int networkBecomesIdle(vector<vector<int>>& edges, vector<int>& patience) {
        int n = patience.size();
        vector<vector<int>> adj(n);
        for (auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
        }
        vector<int> dist(n, -1);
        dist[0] = 0;
        queue<int> q;
        q.push(0);
        while (!q.empty()) {
            int u = q.front();
            q.pop();
            for (int v : adj[u]) {
                if (dist[v] < 0) {
                    dist[v] = dist[u] + 1;
                    q.push(v);
                }
            }
        }
        int idle = 0;
        for (int i = 1; i < n; i++) {
            int roundTrip = 2 * dist[i];
            // Sends go out at multiples of patience[i], strictly before the first reply lands.
            int resends = (roundTrip - 1) / patience[i];
            int lastSend = resends * patience[i];
            int done = lastSend + roundTrip;
            idle = max(idle, done + 1);
        }
        return idle;
    }
};
