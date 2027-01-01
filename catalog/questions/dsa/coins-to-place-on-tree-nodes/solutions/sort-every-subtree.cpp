#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> placedCoins(vector<vector<int>>& edges, vector<int>& cost) {
        int n = cost.size();
        vector<vector<int>> adj(n);
        for (auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
        }
        // Walk from the root: a node's children are its neighbours without its parent.
        vector<vector<int>>& children = adj;
        vector<int> todo = {0};
        while (!todo.empty()) {
            int v = todo.back();
            todo.pop_back();
            for (int w : children[v]) {
                children[w].erase(find(children[w].begin(), children[w].end(), v));
                todo.push_back(w);
            }
        }
        vector<long long> coins;
        for (int u = 0; u < n; u++) {
            vector<int> subtree = {u};
            // The list grows as it is read, until nothing is left below.
            for (size_t at = 0; at < subtree.size(); at++) {
                int x = subtree[at];
                subtree.insert(subtree.end(), children[x].begin(), children[x].end());
            }
            vector<int> ranked = subtree;
            sort(ranked.begin(), ranked.end(), [&](int a, int b) { return cost[a] < cost[b]; });
            long long best = 1;
            if (ranked.size() >= 3) {
                vector<int> low(ranked.begin(), ranked.begin() + 2);
                vector<int> top(ranked.end() - 3, ranked.end());
                long long third = cost[top[0]], second = cost[top[1]], largest = cost[top[2]];
                long long smallest = cost[low[0]], nextSmallest = cost[low[1]];
                long long productTop = largest * second * third;
                long long productMixed = largest * smallest * nextSmallest;
                vector<int> triple = top;
                if (productMixed > productTop) triple = {low[0], low[1], top[2]};
                best = max(0LL, (long long)cost[triple[0]] * cost[triple[1]] * cost[triple[2]]);
            }
            coins.push_back(best);
        }
        return coins;
    }
};
