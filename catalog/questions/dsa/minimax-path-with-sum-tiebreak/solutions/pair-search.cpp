#include <algorithm>
#include <functional>
#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> minimaxPath(int n, vector<vector<int>>& edges, int source, int destination) {
        // First pass: add edges, lightest first, until source and destination are joined.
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
        sort(byWeight.begin(), byWeight.end(), [](const vector<int>& e, const vector<int>& f) { return e[2] < f[2]; });
        int bottleneck = -1;
        for (auto& e : byWeight) {
            int a = e[0], b = e[1], weight = e[2];
            int ra = root(a), rb = root(b);
            if (ra != rb) uf[ra] = rb;
            if (root(source) == root(destination)) {
                bottleneck = weight;
                break;
            }
        }
        if (bottleneck < 0) return {};

        // Second pass: the smallest total, using only edges no heavier than the bottleneck.
        vector<vector<pair<int, int>>> graph(n);
        for (auto& e : edges) {
            int i = e[0], j = e[1], cost = e[2];
            if (cost <= bottleneck) {
                graph[i].push_back({j, cost});
                graph[j].push_back({i, cost});
            }
        }
        vector<long long> dist(n, -1);
        vector<int> parent(n, -1);
        dist[source] = 0;
        priority_queue<pair<long long, int>, vector<pair<long long, int>>, greater<pair<long long, int>>> heap;
        heap.push({0, source});
        while (!heap.empty()) {
            auto [d, u] = heap.top();
            heap.pop();
            if (d != dist[u]) continue;
            for (auto [v, w] : graph[u]) {
                long long reached = d + w;
                if (dist[v] < 0 || reached < dist[v]) {
                    dist[v] = reached;
                    parent[v] = u;
                    heap.push({reached, v});
                }
            }
        }

        vector<int> path;
        for (int node = destination; node != -1; node = parent[node]) path.push_back(node);
        reverse(path.begin(), path.end());
        vector<int> result = {bottleneck, (int)dist[destination]};
        result.insert(result.end(), path.begin(), path.end());
        return result;
    }
};
