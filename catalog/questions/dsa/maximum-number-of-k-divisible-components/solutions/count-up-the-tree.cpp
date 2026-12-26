#include <vector>
using namespace std;

class Solution {
public:
    int maxKDivisibleComponents(int n, vector<vector<int>>& edges, vector<int>& values, int k) {
        vector<vector<int>> adj(n);
        for (auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
        }
        vector<int> parent(n, -1), order, pending = {0};
        vector<bool> seen(n, false);
        seen[0] = true;
        while (!pending.empty()) {
            int node = pending.back();
            pending.pop_back();
            order.push_back(node);
            for (int nxt : adj[node]) {
                if (!seen[nxt]) {
                    seen[nxt] = true;
                    parent[nxt] = node;
                    pending.push_back(nxt);
                }
            }
        }
        vector<long long> rem(n);
        for (int i = 0; i < n; i++) rem[i] = values[i] % k;
        int count = 0;
        for (int i = n - 1; i >= 0; i--) {
            int node = order[i];
            int p = parent[node];
            long long left = rem[node];  // complete: every node below has been taken already
            if (left == 0) {
                count++;  // a finished piece: it can be cut off, and adds nothing to its parent
            } else if (p != -1) {
                long long total = rem[p] + left;
                rem[p] = total % k;
            }
        }
        return count;
    }
};
