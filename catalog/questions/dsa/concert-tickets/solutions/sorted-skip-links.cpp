#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> assignTickets(vector<int>& prices, vector<int>& budgets) {
        vector<int> order = prices;
        sort(order.begin(), order.end());
        int n = order.size();
        // Slot k stands for order[k - 1]; slot 0 means no unsold ticket is left.
        // An unsold slot points to itself, a sold one to a slot before it.
        vector<int> parent(n + 1);
        for (int i = 0; i <= n; i++) parent[i] = i;
        vector<int> result;
        for (int budget : budgets) {
            // The last slot within budget.
            int reach = upper_bound(order.begin(), order.end(), budget) - order.begin();
            int slot = reach;
            while (parent[slot] != slot) {
                int at = slot;
                int link = parent[at];
                parent[at] = parent[link];  // skip a slot, so the next walk is shorter
                slot = parent[at];
            }
            int paid = -1;
            if (slot > 0) {
                paid = order[slot - 1];
                parent[slot] = slot - 1;
            }
            result.push_back(paid);
        }
        return result;
    }
};
