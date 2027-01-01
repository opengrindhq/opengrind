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
        // Give each piece of non-prime nodes a number and keep its nodes.
        vector<int> pieceOf(n + 1, -1);
        vector<vector<int>> pieces;
        for (int s = 1; s <= n; s++) {
            if (prime[s] || pieceOf[s] != -1) continue;
            int piece = pieces.size();
            pieceOf[s] = piece;
            vector<int> pending = {s};
            vector<int> members;
            while (!pending.empty()) {
                int u = pending.back();
                pending.pop_back();
                members.push_back(u);
                for (int w : adj[u]) {
                    if (!prime[w] && pieceOf[w] == -1) {
                        pieceOf[w] = piece;
                        pending.push_back(w);
                    }
                }
            }
            pieces.push_back(members);
        }
        long long total = 0;
        for (int p = 1; p <= n; p++) {
            if (!prime[p]) continue;
            long long before = 0; // nodes in the pieces of p already counted
            for (int w : adj[p]) {
                long long size = prime[w] ? 0 : (long long)pieces[pieceOf[w]].size();
                // Each node of this piece pairs with p itself and with every node counted before.
                long long partners = 1 + before;
                long long added = size * partners;
                total += added;
                before += size;
            }
        }
        return total;
    }
};
