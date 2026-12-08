#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    long long earliestArrival(int n, vector<vector<int>>& edges, vector<int>& periods, int src, int des) {
        vector<vector<pair<int, int>>> adj(n);
        for (auto& e : edges) {
            adj[e[0]].push_back({e[1], e[2]});
            adj[e[1]].push_back({e[0], e[2]});
        }
        const long long inf = 1LL << 62;
        vector<long long> best(n, inf);
        best[src] = 0;
        priority_queue<pair<long long, int>, vector<pair<long long, int>>, greater<pair<long long, int>>> pq;
        pq.push({0, src});
        while (!pq.empty()) {
            auto top = pq.top();
            pq.pop();
            long long t = top.first;
            int u = top.second;
            if (t > best[u]) continue;
            if (u == des) return t;
            long long p = periods[u];
            long long leave = (t + p - 1) / p * p;
            for (auto& nb : adj[u]) {
                long long arrive = leave + nb.second;
                if (arrive < best[nb.first]) {
                    best[nb.first] = arrive;
                    pq.push({arrive, nb.first});
                }
            }
        }
        return -1;
    }
};
