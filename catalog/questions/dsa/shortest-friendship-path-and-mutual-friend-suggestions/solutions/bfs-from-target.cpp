#include <algorithm>
#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> friendshipPath(vector<vector<int>>& graph, int source, int target) {
        int n = graph.size();
        vector<int> dist(n, -1);
        dist[target] = 0;
        queue<int> q;
        q.push(target);
        while (!q.empty()) {
            int u = q.front();
            q.pop();
            for (int v : graph[u]) {
                if (dist[v] == -1) {
                    dist[v] = dist[u] + 1;
                    q.push(v);
                }
            }
        }
        vector<int> path;
        int distance = -1;
        if (dist[source] != -1) {
            distance = dist[source];
            path.push_back(source);
            int cur = source;
            while (cur != target) {
                int best = -1;
                for (int v : graph[cur]) {
                    if (dist[v] == dist[cur] - 1 && (best == -1 || v < best)) best = v;
                }
                cur = best;
                path.push_back(cur);
            }
        }
        vector<bool> blocked(n, false);
        blocked[source] = true;
        for (int f : graph[source]) blocked[f] = true;
        vector<int> counts(n, 0);
        for (int f : graph[source])
            for (int u : graph[f])
                if (!blocked[u]) counts[u]++;
        vector<pair<int, int>> ranked;
        for (int u = 0; u < n; u++)
            if (counts[u] > 0) ranked.push_back({-counts[u], u});
        sort(ranked.begin(), ranked.end());
        vector<int> suggestions;
        for (auto& p : ranked) suggestions.push_back(p.second);
        return {path, vector<int>{distance}, suggestions};
    }
};
