#include <vector>
using namespace std;

class Solution {
public:
    vector<int> finishOrder(int n, vector<vector<int>>& pairs) {
        vector<vector<int>> adj(n);
        vector<int> indeg(n, 0);
        for (auto& p : pairs) {
            adj[p[0]].push_back(p[1]);
            indeg[p[1]]++;
        }
        vector<int> ready;
        for (int i = 0; i < n; i++) if (indeg[i] == 0) ready.push_back(i);
        bool forced = true;
        vector<int> order;
        while (!ready.empty()) {
            if (ready.size() > 1) forced = false;
            int node = ready.back();
            ready.pop_back();
            order.push_back(node);
            for (int nxt : adj[node]) {
                if (--indeg[nxt] == 0) ready.push_back(nxt);
            }
        }
        if ((int)order.size() < n) return {0, -1, -1};
        if (!forced) return {2, -1, -1};
        return {1, order.front(), order.back()};
    }
};
