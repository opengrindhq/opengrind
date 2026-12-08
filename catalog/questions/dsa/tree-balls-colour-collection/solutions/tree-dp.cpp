#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int collectBalls(string colours, vector<vector<int>>& edges, int start, int finish) {
        int n = colours.size();
        vector<int> own(n);
        for (int i = 0; i < n; i++) own[i] = colours[i] == 'R' ? 1 : (colours[i] == 'G' ? 2 : 4);
        vector<vector<int>> adj(n);
        for (auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
        }
        vector<int> parent(n, -1), order;
        vector<bool> seen(n, false);
        order.push_back(finish);
        seen[finish] = true;
        for (size_t h = 0; h < order.size(); h++) {
            int v = order[h];
            for (int w : adj[v]) {
                if (!seen[w]) {
                    seen[w] = true;
                    parent[w] = v;
                    order.push_back(w);
                }
            }
        }
        vector<bool> onRoute(n, false);
        for (int v = start;; v = parent[v]) {
            onRoute[v] = true;
            if (v == finish) break;
        }
        const int INF = 1000000000;
        vector<vector<int>> best(n, vector<int>(8, INF));
        for (int idx = n - 1; idx >= 0; idx--) {
            int v = order[idx];
            vector<int> cur(8, INF);
            cur[own[v]] = 0;
            for (int c : adj[v]) {
                if (c == parent[v]) continue;
                vector<pair<int, int>> options;
                if (onRoute[c]) {
                    for (int m = 0; m < 8; m++)
                        if (best[c][m] < INF) options.push_back({m, 1 + best[c][m]});
                } else {
                    options.push_back({0, 0});
                    for (int m = 0; m < 8; m++)
                        if (best[c][m] < INF) options.push_back({m, 2 + best[c][m]});
                }
                vector<int> nw(8, INF);
                for (int a = 0; a < 8; a++) {
                    if (cur[a] >= INF) continue;
                    for (auto& o : options) {
                        int t = a | o.first;
                        if (cur[a] + o.second < nw[t]) nw[t] = cur[a] + o.second;
                    }
                }
                cur = nw;
            }
            best[v] = cur;
        }
        int walk = best[finish][7];
        return walk >= INF ? -1 : 3 + walk;
    }
};
