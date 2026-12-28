#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long bestSpread(int n, vector<vector<int>>& edges, vector<int>& price) {
        vector<vector<int>> adj(n);
        for (auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
        }

        struct Visit {
            int u;
            int parent;
            long long total;
        };
        long long best = 0;
        for (int root = 0; root < n; root++) {
            // sums[u]: the price sum of the path from this root to u.
            vector<long long> sums(n, 0);
            vector<Visit> stack = {{root, -1, price[root]}};
            while (!stack.empty()) {
                Visit now = stack.back();
                stack.pop_back();
                sums[now.u] = now.total;
                for (int v : adj[now.u]) {
                    if (v != now.parent) stack.push_back({v, now.u, now.total + price[v]});
                }
            }
            long long largest = *max_element(sums.begin(), sums.end());
            long long smallest = *min_element(sums.begin(), sums.end());
            long long spread = largest - smallest;
            best = max(best, spread);
        }
        return best;
    }
};
