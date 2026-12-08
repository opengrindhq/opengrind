#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> shortestDagDistances(int n, vector<vector<int>>& edges) {
        vector<vector<pair<int, int>>> adj(n);
        vector<int> indegree(n, 0);
        for (auto& e : edges) {
            adj[e[0]].push_back({e[1], e[2]});
            indegree[e[1]]++;
        }

        vector<int> order;
        queue<int> ready;
        for (int v = 0; v < n; v++) {
            if (indegree[v] == 0) ready.push(v);
        }
        while (!ready.empty()) {
            int v = ready.front();
            ready.pop();
            order.push_back(v);
            for (auto step : adj[v]) {
                if (--indegree[step.first] == 0) ready.push(step.first);
            }
        }

        vector<int> dist(n, -1);
        dist[0] = 0;
        for (int v : order) {
            if (dist[v] == -1) continue;
            for (auto step : adj[v]) {
                int candidate = dist[v] + step.second;
                if (dist[step.first] == -1 || candidate < dist[step.first]) dist[step.first] = candidate;
            }
        }
        return dist;
    }
};
