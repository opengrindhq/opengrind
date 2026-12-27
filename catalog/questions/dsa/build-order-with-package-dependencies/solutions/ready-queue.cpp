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
            vector<int> found;  // packages met for the first time here
            for (int q : need[p]) {
                if (!seen[q]) {
                    seen[q] = true;
                    members.push_back(q);
                    found.push_back(q);
                }
            }
            for (int q : found) stack.push_back(q);
        }
        // How many unbuilt packages each member still waits for.
        vector<int> waiting(n, 0);
        vector<int> ready, order;
        for (int m : members) {
            waiting[m] = (int)need[m].size();
            if (waiting[m] == 0) ready.push_back(m);
        }
        while (!ready.empty()) {
            int built = ready.back();
            ready.pop_back();
            order.push_back(built);
            vector<int> freed;  // packages left with nothing to wait for
            for (int d : dependents[built]) {
                if (!seen[d]) continue;
                int left = waiting[d] - 1;
                waiting[d] = left;
                if (left == 0) freed.push_back(d);
            }
            for (int d : freed) ready.push_back(d);
        }
        // Each member left unbuilt waits for another left unbuilt, so there is a cycle.
        if (order.size() < members.size()) return {};
        return order;
    }
};
