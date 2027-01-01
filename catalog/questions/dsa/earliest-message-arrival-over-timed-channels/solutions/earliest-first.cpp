#include <algorithm>
#include <climits>
#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int earliestArrival(int n, vector<vector<int>>& channels, int source, int dest) {
        vector<vector<pair<int, int>>> adj(n);
        for (auto& c : channels) {
            adj[c[0]].push_back({c[1], c[2]});
            adj[c[1]].push_back({c[0], c[2]});
        }
        const int inf = INT_MAX;
        vector<int> arrive(n, inf);
        arrive[source] = 0;
        priority_queue<pair<int, int>, vector<pair<int, int>>, greater<pair<int, int>>> heap;
        heap.push({0, source});
        while (!heap.empty()) {
            int time = heap.top().first, u = heap.top().second;
            heap.pop();
            if (time > arrive[u]) continue;
            if (u == dest) return time;
            for (auto& e : adj[u]) {
                int v = e.first, t = e.second;
                int when = max(time, t);
                if (when < arrive[v]) {
                    arrive[v] = when;
                    heap.push({when, v});
                }
            }
        }
        return -1;
    }
};
