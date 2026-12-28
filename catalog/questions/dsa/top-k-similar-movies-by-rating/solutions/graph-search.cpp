#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> topKSimilar(vector<int>& ratings, vector<vector<int>>& edges, int target, int k) {
        int n = ratings.size();
        vector<vector<int>> adj(n);
        for (auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
        }
        vector<bool> seen(n, false);
        seen[target] = true;
        vector<int> todo = {target};
        vector<int> found;
        while (!todo.empty()) {
            int u = todo.back();
            todo.pop_back();
            for (int v : adj[u]) {
                if (!seen[v]) {
                    seen[v] = true;
                    found.push_back(v);
                    todo.push_back(v);
                }
            }
        }
        vector<int> ranked = found;
        sort(ranked.begin(), ranked.end(), [&](int a, int b) {
            if (ratings[a] != ratings[b]) return ratings[a] > ratings[b];
            return a < b;
        });
        vector<int> best(ranked.begin(), ranked.begin() + min(k, (int)ranked.size()));
        return best;
    }
};
