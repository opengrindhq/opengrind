#include <algorithm>
#include <climits>
#include <set>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int collectBalls(string colours, vector<vector<int>>& edges, int start, int finish) {
        int n = colours.size();
        vector<vector<int>> adj(n);
        for (auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
        }

        // Root the tree at finish: parent[v] is the next step towards finish.
        vector<int> parent(n, -1), order{finish};
        for (size_t i = 0; i < order.size(); i++) {
            int v = order[i];
            for (int w : adj[v]) {
                if (w != parent[v]) {
                    parent[w] = v;
                    order.push_back(w);
                }
            }
        }

        vector<bool> onRoute(n, false);
        int route = -1;
        for (int v = start; v != -1; v = parent[v]) {
            onRoute[v] = true;
            route++;
        }

        // detour[v]: the nodes from v up to the route, the route's own node left out.
        vector<set<int>> detour(n);
        for (int v : order) {
            if (!onRoute[v]) {
                detour[v] = detour[parent[v]];
                detour[v].insert(v);
            }
        }

        vector<int> reds, greens, blues;
        for (int v = 0; v < n; v++) {
            if (colours[v] == 'R') reds.push_back(v);
            else if (colours[v] == 'G') greens.push_back(v);
            else blues.push_back(v);
        }
        int best = INT_MAX;
        for (int red : reds) {
            for (int green : greens) {
                for (int blue : blues) {
                    set<int> aside = detour[red];
                    aside.insert(detour[green].begin(), detour[green].end());
                    aside.insert(detour[blue].begin(), detour[blue].end());
                    int side = aside.size();  // one side edge above each of these nodes
                    int walk = route + 2 * side;
                    best = min(best, walk);
                }
            }
        }
        return best == INT_MAX ? -1 : best + 3;
    }
};
