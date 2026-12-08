#include <algorithm>
#include <climits>
#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    int findShortestCycle(int n, vector<vector<int>>& edges) {
        vector<vector<int>> adjacency(n);
        for (const vector<int>& edge : edges) {
            adjacency[edge[0]].push_back(edge[1]);
            adjacency[edge[1]].push_back(edge[0]);
        }
        int best = INT_MAX;
        for (int source = 0; source < n; source++) {
            vector<int> distance(n, -1);
            vector<int> cameFrom(n, -1);
            distance[source] = 0;
            queue<int> pending;
            pending.push(source);
            while (!pending.empty()) {
                int u = pending.front();
                pending.pop();
                for (int v : adjacency[u]) {
                    if (distance[v] == -1) {
                        distance[v] = distance[u] + 1;
                        cameFrom[v] = u;
                        pending.push(v);
                    } else if (v != cameFrom[u]) {
                        best = min(best, distance[u] + distance[v] + 1);
                    }
                }
            }
        }
        return best == INT_MAX ? -1 : best;
    }
};
