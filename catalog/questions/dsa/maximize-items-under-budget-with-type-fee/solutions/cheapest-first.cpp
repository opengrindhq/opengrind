#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxItemsUnderBudget(vector<int>& costs, vector<int>& types, int budget, int fee) {
        auto countWithin = [](const vector<int>& sorted, long long limit) {
            long long total = 0;
            int count = 0;
            for (int cost : sorted) {
                if (total + cost > limit) break;
                total += cost;
                count++;
            }
            return count;
        };
        vector<int> zeroCosts;
        for (size_t i = 0; i < costs.size(); i++) {
            if (types[i] == 0) zeroCosts.push_back(costs[i]);
        }
        sort(zeroCosts.begin(), zeroCosts.end());
        int best = countWithin(zeroCosts, budget);
        long long room = (long long)budget - fee;
        if (room >= 0) {
            vector<int> all = costs;
            sort(all.begin(), all.end());
            best = max(best, countWithin(all, room));
        }
        return best;
    }
};
