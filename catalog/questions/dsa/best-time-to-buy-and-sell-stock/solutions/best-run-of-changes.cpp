#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxProfit(vector<int>& prices) {
        int best = 0;
        int run = 0;
        for (int day = 1; day < (int)prices.size(); day++) {
            int change = prices[day] - prices[day - 1];
            run = max(0, run + change); // below zero, buying today beats carrying on
            best = max(best, run);
        }
        return best;
    }
};
