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
        long long total = 0;
        for (int a = 1; a <= n; a++) {
            // primes[b]: how many primes lie on the path from a to b, both ends included. -1: not reached yet.
            vector<int> primes(n + 1, -1);
            primes[a] = prime[a] ? 1 : 0;
            vector<int> pending = {a};
            while (!pending.empty()) {
                int u = pending.back();
                pending.pop_back();
                for (int w : adj[u]) {
                    if (primes[w] == -1) {
                        primes[w] = primes[u] + (prime[w] ? 1 : 0);
                        pending.push_back(w);
                    }
                }
            }
            // Count each pair once, from the smaller end.
            vector<int> ends;
            for (int b = a + 1; b <= n; b++) {
                if (primes[b] == 1) ends.push_back(b);
            }
            total += ends.size();
        }
        return total;
    }
};
