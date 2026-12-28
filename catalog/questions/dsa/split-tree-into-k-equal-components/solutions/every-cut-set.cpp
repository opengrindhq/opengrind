#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    bool canSplitEqual(vector<vector<int>>& adj, int k) {
        int n = adj.size();
        if (n % k != 0) return false;
        int need = n / k;
        // List the edges outward from node 0, so a is always joined to node 0 before b.
        vector<pair<int, int>> walk = {{-1, 0}};
        for (int i = 0; i < (int)walk.size(); i++) {
            auto [came, a] = walk[i];
            for (int b : adj[a]) {
                if (b != came) walk.push_back({a, b});
            }
        }
        vector<pair<int, int>> edges(walk.begin() + 1, walk.end());
        // k pieces take k - 1 cuts, so try every set of k - 1 edges.
        int m = k - 1, total = edges.size();
        vector<int> chosen(m);
        for (int i = 0; i < m; i++) chosen[i] = i;
        while (true) {
            vector<bool> cut(total, false);
            for (int i : chosen) cut[i] = true;
            // A piece is named by its node nearest to node 0.
            vector<int> top(n), size(n, 0);
            top[0] = 0;
            for (int i = 0; i < total; i++) {
                auto [a, b] = edges[i];
                top[b] = cut[i] ? b : top[a];
            }
            for (int t : top) size[t]++;
            bool good = true;
            for (int t : top) {
                if (size[t] != need) good = false;
            }
            if (good) return true;
            // Move on to the next set of m edges.
            int i = m - 1;
            while (i >= 0 && chosen[i] == total - m + i) i--;
            if (i < 0) return false;
            chosen[i]++;
            for (int j = i + 1; j < m; j++) chosen[j] = chosen[j - 1] + 1;
        }
    }
};
