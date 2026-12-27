#include <vector>
using namespace std;

class Solution {
public:
    double frogPosition(int n, vector<vector<int>>& edges, int t, int target) {
        vector<vector<int>> adj(n + 1);
        for (auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
        }
        vector<int> cameFrom(n + 1, 0);
        // chance[v]: how likely the frog is to be on v now.
        vector<double> chance(n + 1, 0.0);
        chance[1] = 1.0;
        for (int second = 1; second <= t; second++) {
            vector<double> later(n + 1, 0.0);
            for (int v = 1; v <= n; v++) {
                if (chance[v] == 0) continue;
                int ways = (int)adj[v].size() - (v == 1 ? 0 : 1);
                if (ways == 0) {
                    // A dead end: the frog stays, and so does its chance.
                    later[v] = chance[v];
                    continue;
                }
                for (int w : adj[v]) {
                    if (w != cameFrom[v]) {
                        cameFrom[w] = v;
                        later[w] = chance[v] / ways;
                    }
                }
            }
            chance = later;
        }
        return chance[target];
    }
};
