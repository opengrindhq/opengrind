#include <vector>
using namespace std;

class Solution {
public:
    vector<int> shortestDagDistances(int n, vector<vector<int>>& edges) {
        // Relax every edge in the order given, and repeat until no distance changes.
        vector<int> dist(n, -1);
        dist[0] = 0;
        bool changed = true;
        while (changed) {
            changed = false;
            for (auto& e : edges) {
                int u = e[0], v = e[1], w = e[2];
                if (dist[u] != -1 && (dist[v] == -1 || dist[u] + w < dist[v])) {
                    dist[v] = dist[u] + w;
                    changed = true;
                }
            }
        }
        return dist;
    }
};
