#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int earliestTime(int n, vector<vector<int>>& edges, int k) {
        vector<vector<int>> e = edges;
        sort(e.begin(), e.end());
        int m = e.size();
        auto good = [&](int count) {
            vector<vector<int>> adj(n);
            for (int i = 0; i < count; i++) {
                adj[e[i][1]].push_back(e[i][2]);
                adj[e[i][2]].push_back(e[i][1]);
            }
            for (int s = 0; s < n; s++) {
                vector<int> dist(n, -1), order;
                dist[s] = 0;
                order.push_back(s);
                for (size_t h = 0; h < order.size(); h++) {
                    int u = order[h];
                    for (int v : adj[u]) {
                        if (dist[v] < 0) {
                            dist[v] = dist[u] + 1;
                            order.push_back(v);
                        }
                    }
                }
                if ((int)order.size() < n || dist[order.back()] > k) return false;
            }
            return true;
        };
        if (!good(m)) return -1;
        int lo = 0, hi = m - 1;
        while (lo < hi) {
            int mid = (lo + hi) / 2;
            if (good(mid + 1)) hi = mid;
            else lo = mid + 1;
        }
        return e[lo][0];
    }
};
