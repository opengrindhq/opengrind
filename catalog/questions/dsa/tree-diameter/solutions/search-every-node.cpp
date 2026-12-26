#include <algorithm>
#include <queue>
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
        int best = 0;
        for (int start = 0; start < n; start++) {
            vector<int> dist(n, -1);
            dist[start] = 0;
            queue<int> q;
            q.push(start);
            int far = start;
            while (!q.empty()) {
                int node = q.front();
                q.pop();
                far = node;  // the queue gives the nearest first, so the last one out is a farthest node
                for (int nxt : adj[node]) {
                    if (dist[nxt] < 0) {
                        dist[nxt] = dist[node] + 1;
                        q.push(nxt);
                    }
                }
            }
            int reach = dist[far];
            best = max(best, reach);
        }
        return best;
    }
};
