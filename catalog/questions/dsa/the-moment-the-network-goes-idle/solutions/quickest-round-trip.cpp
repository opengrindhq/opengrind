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
            // The last resend is the latest multiple of patience[i] that is still before the reply lands.
            int lastSend = (roundTrip - 1) / patience[i] * patience[i];
            idle = max(idle, lastSend + roundTrip + 1);
        }
        return idle;
    }
};
