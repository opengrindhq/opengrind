#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minTrioDegree(int n, vector<vector<int>>& edges) {
        vector<vector<int>> adj(n + 1);
        vector<vector<bool>> linked(n + 1, vector<bool>(n + 1, false));
        for (auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
            linked[e[0]][e[1]] = linked[e[1]][e[0]] = true;
        }
        vector<int> deg(n + 1);
        for (int i = 0; i <= n; i++) deg[i] = adj[i].size();
        for (auto& list : adj)
            sort(list.begin(), list.end(), [&](int a, int b) { return deg[a] < deg[b]; });
        int best = -1;
        for (auto& e : edges) {
            int u = e[0], v = e[1];
            for (int w : adj[u]) {
                if (linked[v][w]) {
                    int d = deg[u] + deg[v] + deg[w] - 6;
                    if (best == -1 || d < best) best = d;
                    break;
                }
            }
        }
        return best;
    }
};
