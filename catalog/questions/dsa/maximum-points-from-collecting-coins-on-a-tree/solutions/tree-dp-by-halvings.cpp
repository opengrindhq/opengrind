#include <algorithm>
#include <array>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumPoints(vector<vector<int>>& edges, vector<int>& coins, int k) {
        int n = coins.size();
        vector<vector<int>> adj(n);
        for (auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
        }
        vector<int> parent(n, -1), order;
        vector<bool> seen(n, false);
        seen[0] = true;
        vector<int> stack = {0};
        while (!stack.empty()) {
            int v = stack.back();
            stack.pop_back();
            order.push_back(v);
            for (int w : adj[v]) {
                if (!seen[w]) {
                    seen[w] = true;
                    parent[w] = v;
                    stack.push_back(w);
                }
            }
        }

        const int LEVELS = 15;
        vector<array<long long, LEVELS>> total(n);
        long long answer = 0;
        for (int i = n - 1; i >= 0; i--) {
            int v = order[i];
            array<long long, LEVELS> row{};
            for (int d = 0; d < LEVELS; d++) {
                long long cur = coins[v] >> d;
                long long keep = cur - k + total[v][d];
                long long halve = (cur >> 1) + total[v][min(d + 1, LEVELS - 1)];
                row[d] = max(keep, halve);
            }
            if (v == 0) answer = row[0];
            if (parent[v] >= 0)
                for (int d = 0; d < LEVELS; d++) total[parent[v]][d] += row[d];
        }
        return (int)answer;
    }
};
