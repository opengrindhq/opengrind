#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> assignTickets(vector<int>& prices, vector<int>& budgets) {
        vector<int> order = prices;
        sort(order.begin(), order.end());
        int n = order.size();
        // Slot k stands for order[k - 1]; slot 0 means no unsold ticket is at or below it.
        vector<int> parent(n + 1);
        for (int i = 0; i <= n; i++) parent[i] = i;
        auto find = [&](int x) -> int {
            while (parent[x] != x) {
                parent[x] = parent[parent[x]];
                x = parent[x];
            }
            return x;
        };
        vector<int> result;
        for (int budget : budgets) {
            int slot = find((int)(upper_bound(order.begin(), order.end(), budget) - order.begin()));
            if (slot == 0) {
                result.push_back(-1);
            } else {
                result.push_back(order[slot - 1]);
                parent[slot] = slot - 1;
            }
        }
        return result;
    }
};
