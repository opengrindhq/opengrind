#include <vector>
using namespace std;

class Solution {
public:
    vector<int> buildOrder(int n, vector<vector<int>>& deps, int target) {
        vector<vector<int>> need(n), dependents(n);
        for (auto& edge : deps) {
            need[edge[0]].push_back(edge[1]);
            dependents[edge[1]].push_back(edge[0]);
        }
        // Collect every package the target needs, directly or through others.
        vector<bool> seen(n, false);
        vector<int> members = {target};
        vector<int> stack = {target};
        seen[target] = true;
        while (!stack.empty()) {
            int p = stack.back();
            stack.pop_back();
            for (int q : need[p]) {
                if (!seen[q]) {
                    seen[q] = true;
                    members.push_back(q);
                    stack.push_back(q);
                }
            }
        }
        vector<int> waiting(n, 0), ready, order;
        for (int p : members) {
            waiting[p] = (int)need[p].size();
            if (waiting[p] == 0) ready.push_back(p);
        }
        while (!ready.empty()) {
            int p = ready.back();
            ready.pop_back();
            order.push_back(p);
            for (int d : dependents[p]) {
                if (seen[d] && --waiting[d] == 0) ready.push_back(d);
            }
        }
        if (order.size() < members.size()) return {};
        return order;
    }
};
