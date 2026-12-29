#include <numeric>
#include <vector>
using namespace std;

// COPRIME[x] lists the values from 1 to 50 that are coprime with x.
static const vector<vector<int>> COPRIME = [] {
    vector<vector<int>> lists(51);
    for (int x = 1; x <= 50; x++)
        for (int y = 1; y <= 50; y++)
            if (gcd(x, y) == 1) lists[x].push_back(y);
    return lists;
}();

class Solution {
public:
    vector<int> getCoprimes(vector<int>& nums, vector<vector<int>>& edges) {
        int n = nums.size();
        vector<vector<int>> adj(n);
        for (auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
        }

        vector<int> answer(n, -1), parent(n, -1), depth(n, 0), saved(n, -1);
        // deepest[value] is the deepest node on the current path that holds that value.
        vector<int> deepest(51, -1);
        vector<int> stack = {0};
        while (!stack.empty()) {
            int v = stack.back();
            stack.pop_back();
            if (v < 0) {
                int node = ~v;
                deepest[nums[node]] = saved[node];
                continue;
            }
            int x = nums[v];
            const vector<int>& coprime = COPRIME[x];
            vector<int> near;
            for (int y : coprime)
                if (deepest[y] != -1) near.push_back(deepest[y]);
            int best = -1;
            for (int u : near)
                if (best == -1 || depth[u] > depth[best]) best = u;
            answer[v] = best;
            saved[v] = deepest[x];
            deepest[x] = v;
            stack.push_back(~v);
            for (int w : adj[v]) {
                if (w != parent[v]) {
                    parent[w] = v;
                    depth[w] = depth[v] + 1;
                    stack.push_back(w);
                }
            }
        }
        return answer;
    }
};
