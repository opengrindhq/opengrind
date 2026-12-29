#include <vector>
using namespace std;

class Solution {
public:
    vector<int> assignTickets(vector<int>& prices, vector<int>& budgets) {
        vector<int> remaining = prices;
        vector<int> result;
        for (int budget : budgets) {
            int best = -1;
            int bestIndex = -1;
            for (int i = 0; i < (int)remaining.size(); i++) {
                int price = remaining[i];
                if (price <= budget && price > best) {
                    best = price;
                    bestIndex = i;
                }
            }
            result.push_back(best);  // still -1 when no unsold ticket fits
            if (bestIndex != -1) remaining.erase(remaining.begin() + bestIndex);
        }
        return result;
    }
};
