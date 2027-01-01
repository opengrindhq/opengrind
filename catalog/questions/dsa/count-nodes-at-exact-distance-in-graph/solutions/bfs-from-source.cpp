#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countAtDistance(int n, vector<vector<int>>& edges, vector<vector<int>>& queries) {
        vector<vector<int>> adj(n + 1);
        for (auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
        }
        vector<int> answers;
        for (auto& qr : queries) {
            int s = qr[0], t = qr[1];
            vector<int> dist(n + 1, -1);
            dist[s] = 0;
            queue<int> q;
            q.push(s);
            while (!q.empty()) {
                int u = q.front();
                q.pop();
                int far = dist[u] + 1;
                for (int w : adj[u]) {
                    if (dist[w] < 0) {
                        dist[w] = far;
                        q.push(w);
                    }
                }
            }
            int count = 0;
            for (int i = 1; i <= n; i++) {
                if (dist[i] == t) count++;
            }
            answers.push_back(count);
        }
        return answers;
    }
};
