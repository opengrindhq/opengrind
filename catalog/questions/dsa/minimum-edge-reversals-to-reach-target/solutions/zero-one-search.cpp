#include <climits>
#include <deque>
#include <vector>
using namespace std;

class Solution {
public:
    int minReversals(int n, vector<vector<int>>& edges, int start, int target) {
        vector<vector<int>> forward(n), backward(n);
        for (auto& e : edges) {
            forward[e[0]].push_back(e[1]);
            backward[e[1]].push_back(e[0]);
        }
        const int INF = INT_MAX;
        vector<int> dist(n, INF);
        dist[start] = 0;
        deque<int> dq{start};
        while (!dq.empty()) {
            int u = dq.front();
            dq.pop_front();
            for (int v : forward[u]) {
                if (dist[u] < dist[v]) {
                    dist[v] = dist[u];
                    dq.push_front(v);
                }
            }
            for (int w : backward[u]) {
                if (dist[u] + 1 < dist[w]) {
                    dist[w] = dist[u] + 1;
                    dq.push_back(w);
                }
            }
        }
        return dist[target] == INF ? -1 : dist[target];
    }
};
