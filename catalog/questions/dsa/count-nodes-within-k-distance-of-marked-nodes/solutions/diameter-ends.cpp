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
        vector<int> d0 = distances(marked[0]);
        int a = marked[0];
        for (int m : marked) {
            if (d0[m] > d0[a]) a = m;
        }
        vector<int> da = distances(a);
        int b = a;
        for (int m : marked) {
            if (da[m] > da[b]) b = m;
        }
        vector<int> db = distances(b);
        int count = 0;
        for (int v = 0; v < n; v++) {
            int worst = max(da[v], db[v]); // how far v's farthest marked node is
            if (worst < k) count++;
        }
        return count;
    }
};
