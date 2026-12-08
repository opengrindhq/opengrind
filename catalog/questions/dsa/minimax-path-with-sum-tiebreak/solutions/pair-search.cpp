#include <algorithm>
#include <functional>
#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> minimaxPath(int n, vector<vector<int>>& edges, int source, int destination) {
        vector<int> uf(n);
        for (int i = 0; i < n; i++) uf[i] = i;
        auto root = [&](int x) {
            while (uf[x] != x) {
                uf[x] = uf[uf[x]];
                x = uf[x];
            }
            return x;
        };
        vector<vector<int>> byWeight = edges;
        sort(byWeight.begin(), byWeight.end(), [](const vector<int>& a, const vector<int>& b) { return a[2] < b[2]; });
        int bottleneck = -1;
        for (auto& e : byWeight) {
            int ru = root(e[0]), rv = root(e[1]);
            if (ru != rv) uf[ru] = rv;
            if (root(source) == root(destination)) {
                bottleneck = e[2];
                break;
            }
        }
        if (bottleneck < 0) return {};
        vector<vector<pair<int, int>>> graph(n);
        for (auto& e : edges) {
            if (e[2] <= bottleneck) {
                graph[e[0]].push_back({e[1], e[2]});
                graph[e[1]].push_back({e[0], e[2]});
            }
        }
        vector<long long> dist(n, -1);
        vector<int> parent(n, -1);
        dist[source] = 0;
        priority_queue<pair<long long, int>, vector<pair<long long, int>>, greater<pair<long long, int>>> pq;
        pq.push({0, source});
        while (!pq.empty()) {
            auto [d, u] = pq.top();
            pq.pop();
            if (d != dist[u]) continue;
            for (auto [v, w] : graph[u]) {
                long long nd = d + w;
                if (dist[v] < 0 || nd < dist[v]) {
                    dist[v] = nd;
                    parent[v] = u;
                    pq.push({nd, v});
                }
            }
        }
        vector<int> path;
        for (int v = destination; v != -1; v = parent[v]) path.push_back(v);
        reverse(path.begin(), path.end());
        vector<int> result = {bottleneck, (int)dist[destination]};
        result.insert(result.end(), path.begin(), path.end());
        return result;
    }
};
