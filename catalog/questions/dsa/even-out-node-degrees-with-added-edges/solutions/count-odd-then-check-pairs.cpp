#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    bool isPossible(int n, vector<vector<int>>& edges) {
        vector<unordered_set<int>> adj(n + 1);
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
            // Both new edges must meet at a third node joined to neither. u and v rule themselves out: they are joined.
            for (int w = 1; w <= n; w++) {
                bool free = !adj[u].count(w) && !adj[v].count(w);
                if (free) {
                    return true;
                }
            }
            return false;
        }
        if (odd.size() == 4) {
            int a = odd[0], b = odd[1], c = odd[2], d = odd[3];
            vector<vector<int>> pairings = {{a, b, c, d}, {a, c, b, d}, {a, d, b, c}};
            for (auto& way : pairings) {
                int p = way[0], q = way[1], r = way[2], s = way[3];
                bool free = !adj[p].count(q) && !adj[r].count(s);
                if (free) {
                    return true;
                }
            }
        }
        return false;
    }
};
