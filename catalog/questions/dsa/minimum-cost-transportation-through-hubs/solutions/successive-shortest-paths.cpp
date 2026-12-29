#include <algorithm>
#include <deque>
#include <vector>
using namespace std;

struct Edge {
    int to, rev;
    long long cap, cost;
};

class Solution {
public:
    int minTransportCost(vector<int>& supply, vector<int>& demand, vector<int>& hub_capacity, vector<vector<int>>& to_hub, vector<vector<int>>& from_hub) {
        int n = supply.size(), h = hub_capacity.size(), m = demand.size();
        int N = 2 + n + 2 * h + m, S = 0, T = N - 1;
        const long long BIG = 1000000000000000LL, INF = 1000000000000000000LL;
        vector<vector<Edge>> graph(N);
        auto add = [&](int u, int v, long long cap, long long cost) {
            graph[u].push_back({v, (int)graph[v].size(), cap, cost});
            graph[v].push_back({u, (int)graph[u].size() - 1, 0, -cost});
        };
        for (int i = 0; i < n; i++) {
            add(S, 1 + i, supply[i], 0);
            for (int j = 0; j < h; j++) add(1 + i, 1 + n + j, BIG, to_hub[i][j]);
        }
        for (int j = 0; j < h; j++) {
            add(1 + n + j, 1 + n + h + j, hub_capacity[j], 0);
            for (int k = 0; k < m; k++) add(1 + n + h + j, 1 + n + 2 * h + k, BIG, from_hub[j][k]);
        }
        for (int k = 0; k < m; k++) add(1 + n + 2 * h + k, T, demand[k], 0);
        long long need = 0;
        for (int d : demand) need += d;
        long long flow = 0, total = 0;
        while (flow < need) {
            vector<long long> dist(N, INF);
            vector<int> pv(N, -1), pe(N, -1);
            vector<bool> inq(N, false);
            deque<int> q;
            dist[S] = 0;
            q.push_back(S);
            inq[S] = true;
            while (!q.empty()) {
                int u = q.front();
                q.pop_front();
                inq[u] = false;
                for (int e = 0; e < (int)graph[u].size(); e++) {
                    Edge &ed = graph[u][e];
                    if (ed.cap > 0 && dist[u] + ed.cost < dist[ed.to]) {
                        dist[ed.to] = dist[u] + ed.cost;
                        pv[ed.to] = u;
                        pe[ed.to] = e;
                        if (!inq[ed.to]) {
                            inq[ed.to] = true;
                            q.push_back(ed.to);
                        }
                    }
                }
            }
            long long price = dist[T];
            if (price >= INF) break;
            long long push = need - flow;
            for (int v = T; v != S; v = pv[v]) push = min(push, graph[pv[v]][pe[v]].cap);
            for (int v = T; v != S; v = pv[v]) {
                Edge &ed = graph[pv[v]][pe[v]];
                ed.cap -= push;
                graph[v][ed.rev].cap += push;
            }
            flow += push;
            total += push * price;
        }
        return flow == need ? (int)total : -1;
    }
};
