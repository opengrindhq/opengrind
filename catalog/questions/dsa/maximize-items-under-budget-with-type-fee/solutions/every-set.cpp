#include <vector>
using namespace std;

class Solution {
public:
    int maxItemsUnderBudget(vector<int>& costs, vector<int>& types, int budget, int fee) {
        // Try every set of items, and keep the largest count among the sets the budget covers.
        int n = (int)costs.size();
        int best = 0;
        for (long long mask = 0; mask < (1LL << n); mask++) {
            // Bit i of mask says whether item i is taken.
            vector<int> taken;
            long long total = 0;
            long long charge = 0;
            for (int i = 0; i < n; i++) {
                if ((mask >> i) & 1) {
                    taken.push_back(costs[i]);
                    total += costs[i];
                    if (types[i] == 1) charge = fee;  // paid once, however many type-1 items are taken
                }
            }
            long long paid = total + charge;
            if (paid <= budget && (int)taken.size() > best) {
                best = (int)taken.size();
            }
        }
        return best;
    }
};
