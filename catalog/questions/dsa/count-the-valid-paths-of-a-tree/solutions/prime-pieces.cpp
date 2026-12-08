#include <vector>
using namespace std;

class Solution {
public:
    long long countPaths(int n, vector<vector<int>>& edges) {
        vector<bool> prime(n + 1, true);
        prime[0] = false;
        prime[1] = false;
        for (int i = 2; i * i <= n; i++) {
            if (prime[i]) {
                for (int j = i * i; j <= n; j += i) prime[j] = false;
            }
        }
        vector<vector<int>> adj(n + 1);
        for (auto &e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
        }
        // Label each piece of non-prime nodes and record its size.
        vector<int> comp(n + 1, -1);
        vector<long long> sizes;
        for (int s = 1; s <= n; s++) {
            if (prime[s] || comp[s] != -1) continue;
            int id = sizes.size();
            comp[s] = id;
            vector<int> pending = {s};
            long long size = 0;
            while (!pending.empty()) {
                int u = pending.back();
                pending.pop_back();
                size++;
                for (int w : adj[u]) {
                    if (!prime[w] && comp[w] == -1) {
                        comp[w] = id;
                        pending.push_back(w);
                    }
                }
            }
            sizes.push_back(size);
        }
        long long total = 0;
        for (int p = 1; p <= n; p++) {
            if (!prime[p]) continue;
            long long s = 0, squares = 0;
            for (int w : adj[p]) {
                if (prime[w]) continue;
                long long size = sizes[comp[w]];
                s += size;
                squares += size * size;
            }
            total += s + (s * s - squares) / 2;
        }
        return total;
    }
};
