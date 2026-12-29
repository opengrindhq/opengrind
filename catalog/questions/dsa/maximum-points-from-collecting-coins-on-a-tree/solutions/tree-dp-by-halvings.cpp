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

        // Coins are at most 10^4 < 2^14, so after 14 halvings a node holds nothing and the cap is exact.
        const int LEVELS = 15;
        vector<array<long long, LEVELS>> total(n);
        long long answer = 0;
        for (int i = n - 1; i >= 0; i--) {
            int v = order[i];
            auto& below = total[v];
            // Each array has one entry for every number of halvings d above v.
            array<long long, LEVELS> left{}, first{}, second{}, best{};
            for (int d = 0; d < LEVELS; d++) {
                left[d] = coins[v] >> d;
                first[d] = left[d] - k + below[d];
                second[d] = (left[d] >> 1) + below[min(d + 1, LEVELS - 1)];
                best[d] = max(first[d], second[d]);
            }
            if (v == 0) answer = best[0];
            if (parent[v] >= 0) {
                auto& up = total[parent[v]];
                for (int d = 0; d < LEVELS; d++) up[d] += best[d];
            }
        }
        return (int)answer;
    }
};
