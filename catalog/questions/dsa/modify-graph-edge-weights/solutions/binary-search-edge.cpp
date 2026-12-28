#include <algorithm>
#include <functional>
#include <queue>
#include <utility>
#include <vector>
using namespace std;

typedef long long ll;
const ll LIMIT = 2000000000LL;
const ll INF = 1000000000000000000LL;

class Solution {
public:
    vector<vector<int>> modifiedGraphEdges(int n, vector<vector<int>>& edges, int source, int destination, int target) {
        vector<vector<pair<int, int>>> adj(n);  // (neighbour, edge index)
        vector<int> unknown;
        for (int i = 0; i < (int)edges.size(); i++) {
            adj[edges[i][0]].push_back(make_pair(edges[i][1], i));
            adj[edges[i][1]].push_back(make_pair(edges[i][0], i));
            if (edges[i][2] == -1) unknown.push_back(i);
        }
        int m = (int)unknown.size();

        // The first k unknown edges get weight 1; the rest get the largest allowed weight.
        auto weightsWith = [&](int k) {
            vector<ll> w(edges.size());
            for (size_t i = 0; i < edges.size(); i++) w[i] = edges[i][2];
            for (int j = 0; j < m; j++) w[unknown[j]] = j < k ? 1 : LIMIT;
            return w;
        };

        // Dijkstra from start, ignoring the edge numbered skip.
        auto distFrom = [&](const vector<ll>& w, int start, int skip) {
            vector<ll> dist(n, INF);
            dist[start] = 0;
            priority_queue<pair<ll, int>, vector<pair<ll, int>>, greater<pair<ll, int>>> heap;
            heap.push(make_pair(0LL, start));
            while (!heap.empty()) {
                ll d = heap.top().first;
                int u = heap.top().second;
                heap.pop();
                if (d > dist[u]) continue;
                for (size_t t = 0; t < adj[u].size(); t++) {
                    int v = adj[u][t].first;
                    int i = adj[u][t].second;
                    if (i != skip && d + w[i] < dist[v]) {
                        dist[v] = d + w[i];
                        heap.push(make_pair(dist[v], v));
                    }
                }
            }
            return dist;
        };

        auto distEnd = [&](int k) { return distFrom(weightsWith(k), source, -1)[destination]; };

        auto toOutput = [&](const vector<ll>& w) {
            vector<vector<int>> out;
            for (size_t i = 0; i < edges.size(); i++) {
                vector<int> row;
                row.push_back(edges[i][0]);
                row.push_back(edges[i][1]);
                row.push_back((int)w[i]);
                out.push_back(row);
            }
            return out;
        };

        ll top = distEnd(0);
        if (top < target) return vector<vector<int>>();
        if (top == target) return toOutput(weightsWith(0));
        ll bottom = distEnd(m);
        if (bottom > target) return vector<vector<int>>();

        // distEnd(k) never rises as k grows, so find the first k that reaches the target.
        int lo = 1, hi = m;
        while (lo < hi) {
            int mid = (lo + hi) / 2;
            ll shortest = distEnd(mid);
            if (shortest <= target) hi = mid;
            else lo = mid + 1;
        }

        vector<ll> w = weightsWith(lo - 1);
        int e = unknown[lo - 1];
        int u = edges[e][0], v = edges[e][1];
        vector<ll> ds = distFrom(w, source, e);
        vector<ll> dt = distFrom(w, destination, e);
        // The shortest route through e is w[e] plus two distances that avoid e. Pick w[e] so it totals the target.
        ll oneWay = ds[u] + dt[v];
        ll otherWay = ds[v] + dt[u];
        ll rest = min(oneWay, otherWay);
        ll fixed = target - rest;
        w[e] = fixed;

        return toOutput(w);
    }
};
