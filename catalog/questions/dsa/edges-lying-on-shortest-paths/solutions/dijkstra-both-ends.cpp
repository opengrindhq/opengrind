#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    const long long INF = 1000000000000000000LL;

    vector<long long> shortestFrom(const vector<vector<pair<int, long long>>>& adj, int source) {
        vector<long long> dist(adj.size(), INF);
        dist[source] = 0;
        priority_queue<pair<long long, int>, vector<pair<long long, int>>, greater<pair<long long, int>>> pq;
        pq.push(make_pair(0LL, source));
        while (!pq.empty()) {
            pair<long long, int> cur = pq.top();
            pq.pop();
            long long d = cur.first;
            int u = cur.second;
            if (d > dist[u]) continue;
            for (const pair<int, long long>& edge : adj[u]) {
                int v = edge.first;
                long long nd = d + edge.second;
                if (nd < dist[v]) {
                    dist[v] = nd;
                    pq.push(make_pair(nd, v));
                }
            }
        }
        return dist;
    }

    vector<bool> markShortestEdges(int n, vector<vector<int>>& edges) {
        vector<vector<pair<int, long long>>> adj(n);
        for (const vector<int>& e : edges) {
            adj[e[0]].push_back(make_pair(e[1], (long long)e[2]));
            adj[e[1]].push_back(make_pair(e[0], (long long)e[2]));
        }
        vector<long long> fromStart = shortestFrom(adj, 0);
        vector<long long> fromEnd = shortestFrom(adj, n - 1);
        vector<bool> answer(edges.size(), false);
        long long best = fromStart[n - 1];
        if (best >= INF) return answer;
        for (size_t i = 0; i < edges.size(); i++) {
            long long a = edges[i][0], b = edges[i][1], w = edges[i][2];
            long long oneWay = fromStart[a] + w + fromEnd[b];
            long long otherWay = fromStart[b] + w + fromEnd[a];
            answer[i] = oneWay == best || otherWay == best;
        }
        return answer;
    }
};
