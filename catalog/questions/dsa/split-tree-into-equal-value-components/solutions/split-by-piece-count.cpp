#include <vector>
using namespace std;

class Solution {
public:
    int componentValue(vector<int>& nums, vector<vector<int>>& edges) {
        int n = nums.size();
        int total = 0;
        for (int x : nums) total += x;

        vector<vector<int>> neighbors(n);
        for (auto& e : edges) {
            neighbors[e[0]].push_back(e[1]);
            neighbors[e[1]].push_back(e[0]);
        }

        // Root the tree at node 0. Every node comes before its children in `order`.
        vector<int> parent(n, -1), order;
        vector<bool> seen(n, false);
        vector<int> todo = {0};
        seen[0] = true;
        while (!todo.empty()) {
            int node = todo.back();
            todo.pop_back();
            order.push_back(node);
            for (int nxt : neighbors[node]) {
                if (!seen[nxt]) {
                    seen[nxt] = true;
                    parent[nxt] = node;
                    todo.push_back(nxt);
                }
            }
        }

        for (int pieces = n; pieces >= 1; pieces--) {
            int rest = total % pieces;
            if (rest != 0) continue;
            int target = total / pieces;
            vector<int> left(nums);  // left[v]: the worth of v and what is still joined below it
            int cuts = 0;
            bool ok = true;
            for (int i = n - 1; i >= 0; i--) {
                int v = order[i];
                int held = left[v];
                int p = parent[v];
                if (held > target) {
                    ok = false;
                    break;
                }
                if (held == target) {
                    cuts++;
                    left[v] = 0;
                }
                if (p != -1) left[p] += left[v];
            }
            if (ok && cuts == pieces) return pieces - 1;
        }
        return 0;
    }
};
