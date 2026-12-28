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
        vector<int> parent(n, -1), order;
        vector<bool> seen(n, false);
        order.push_back(finish);
        seen[finish] = true;
        for (size_t i = 0; i < order.size(); i++) {
            int v = order[i];
            for (int w : adj[v]) {
                if (!seen[w]) {
                    seen[w] = true;
                    parent[w] = v;
                    order.push_back(w);
                }
            }
        }

        // The route from start up to finish: its edges are walked once.
        vector<bool> onRoute(n, false);
        for (int v = start; v != -1; v = parent[v]) onRoute[v] = true;

        const int INF = 1000000000;
        // best[v][s]: fewest edges walked inside v's branch to collect exactly the colour set s.
        // At first a branch is only its top node, whose colour takes no walking.
        vector<vector<int>> best(n, vector<int>(8, INF));
        for (int v = 0; v < n; v++) {
            int bit = colours[v] == 'R' ? 1 : (colours[v] == 'G' ? 2 : 4);
            best[v][bit] = 0;
        }

        // Join every branch into its parent's, from the bottom up.
        for (int i = n - 1; i > 0; i--) {
            int c = order[i];
            int v = parent[c];
            int step;
            vector<int> joined;
            if (onRoute[c]) {
                step = 1;
                joined.assign(8, INF);  // the route has to be walked
            } else {
                step = 2;
                joined = best[v];       // a side branch may be skipped
            }
            for (int have = 0; have < 8; have++) {
                if (best[v][have] == INF) continue;
                for (int more = 0; more < 8; more++) {
                    int walk = best[v][have] + step + best[c][more];
                    if (walk < joined[have | more]) joined[have | more] = walk;
                }
            }
            best[v] = joined;
        }

        int walk = best[finish][7];
        return walk == INF ? -1 : walk + 3;
    }
};
