#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int rootCount(vector<vector<int>>& edges, vector<vector<int>>& guesses, int k) {
        int n = (int)edges.size() + 1;
        vector<vector<int>> adj(n);
        for (auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
        }
        unordered_set<long long> guessed;
        for (auto& g : guesses) guessed.insert((long long)g[0] * n + g[1]);
        vector<int> parent(n, -1), order = {0};
        vector<bool> seen(n, false);
        seen[0] = true;
        for (size_t i = 0; i < order.size(); i++) {
            int u = order[i];
            for (int w : adj[u]) {
                if (!seen[w]) {
                    seen[w] = true;
                    parent[w] = u;
                    order.push_back(w);
                }
            }
        }
        vector<int> correct(n, 0);
        for (auto& g : guesses)
            if (parent[g[1]] == g[0]) correct[0]++;
        for (size_t i = 1; i < order.size(); i++) {
            int v = order[i], p = parent[v];
            // Moving the root from p to v swaps who is the parent on this one edge, and on no other.
            int lost = guessed.count((long long)p * n + v) ? 1 : 0;
            int gained = guessed.count((long long)v * n + p) ? 1 : 0;
            correct[v] = correct[p] - lost + gained;
        }
        int answer = 0;
        for (int c : correct)
            if (c >= k) answer++;
        return answer;
    }
};
