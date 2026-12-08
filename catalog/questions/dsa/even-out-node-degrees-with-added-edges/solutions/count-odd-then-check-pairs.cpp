#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    bool isPossible(int n, vector<vector<int>>& edges) {
        vector<set<int>> adj(n + 1);
        for (auto& e : edges) {
            adj[e[0]].insert(e[1]);
            adj[e[1]].insert(e[0]);
        }
        vector<int> odd;
        for (int v = 1; v <= n; v++) {
            if (adj[v].size() % 2 == 1) {
                odd.push_back(v);
            }
        }
        if (odd.empty()) {
            return true;
        }
        if (odd.size() == 2) {
            int u = odd[0], v = odd[1];
            if (!adj[u].count(v)) {
                return true;
            }
            // Both new edges must meet at a third node that is not joined to either one yet.
            set<int> taken(adj[u]);
            taken.insert(adj[v].begin(), adj[v].end());
            taken.insert(u);
            taken.insert(v);
            return (int)taken.size() < n;
        }
        if (odd.size() == 4) {
            int a = odd[0], b = odd[1], c = odd[2], d = odd[3];
            return (!adj[a].count(b) && !adj[c].count(d))
                || (!adj[a].count(c) && !adj[b].count(d))
                || (!adj[a].count(d) && !adj[b].count(c));
        }
        return false;
    }
};
