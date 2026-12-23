#include <vector>
using namespace std;

class Solution {
public:
    vector<int> shortestDistances(int n, vector<vector<int>>& edges) {
        const int INF = 1000000000;
        vector<int> dist(n, INF);
        dist[0] = 0;
        bool changed = true;
        while (changed) {
            changed = false;
            for (auto& e : edges) {
                int u = e[0], v = e[1];
                if (dist[u] + 1 < dist[v]) {
                    dist[v] = dist[u] + 1;
                    changed = true;
                }
                if (dist[v] + 1 < dist[u]) {
                    dist[u] = dist[v] + 1;
                    changed = true;
                }
            }
        }
        for (int& d : dist) {
            if (d == INF) d = -1;
        }
        return dist;
    }
};
