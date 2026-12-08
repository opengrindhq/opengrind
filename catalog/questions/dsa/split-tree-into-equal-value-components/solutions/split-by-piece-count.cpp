#include <vector>
using namespace std;

class Solution {
public:
    int componentValue(vector<int>& nums, vector<vector<int>>& edges) {
        int n = nums.size();
        int total = 0;
        for (int x : nums) total += x;

        vector<vector<int>> adj(n);
        for (auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
        }

        vector<int> parent(n, -1), order;
        vector<bool> seen(n, false);
        vector<int> todo = {0};
        seen[0] = true;
        while (!todo.empty()) {
            int v = todo.back();
            todo.pop_back();
            order.push_back(v);
            for (int u : adj[v]) {
                if (!seen[u]) {
                    seen[u] = true;
                    parent[u] = v;
                    todo.push_back(u);
                }
            }
        }

        for (int pieces = n; pieces >= 1; pieces--) {
            if (total % pieces != 0) continue;
            int target = total / pieces;
            vector<int> left(nums);
            int cuts = 0;
            bool ok = true;
            for (int i = n - 1; i >= 0; i--) {
                int v = order[i];
                if (left[v] > target) {
                    ok = false;
                    break;
                }
                if (left[v] == target) {
                    cuts++;
                    left[v] = 0;
                }
                if (parent[v] != -1) left[parent[v]] += left[v];
            }
            if (ok && cuts == pieces) return pieces - 1;
        }
        return 0;
    }
};
