#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxItemsUnderBudget(vector<int>& costs, vector<int>& types, int budget, int fee) {
        auto countWithin = [](const vector<int>& ordered, int limit) {
            int total = 0;
            int count = 0;
            for (int cost : ordered) {
                int after = total + cost;  // at most the budget plus one cost, so it fits an int
                if (after > limit) break;  // every later item costs at least as much
                total = after;
                count++;
            }
            return count;
        };
        vector<int> zeros;
        for (size_t i = 0; i < costs.size(); i++) {
            if (types[i] == 0) zeros.push_back(costs[i]);
        }
        sort(zeros.begin(), zeros.end());
        vector<int> items = costs;
        sort(items.begin(), items.end());
        int room = budget - fee;

        // No type-1 item: only the type-0 items are in play, with the whole budget.
        int without = countWithin(zeros, budget);
        // The fee is paid: any mix of items may be used, with what the fee leaves.
        int paying = room >= 0 ? countWithin(items, room) : 0;
        return max(without, paying);
    }
};
