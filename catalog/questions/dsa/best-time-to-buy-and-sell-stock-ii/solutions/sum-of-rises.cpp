#include <vector>
using namespace std;

class Solution {
public:
    int maxProfit(vector<int>& prices) {
        int total = 0;
        for (int day = 1; day < (int)prices.size(); day++) {
            int yesterday = prices[day - 1];
            int today = prices[day];
            int change = today - yesterday;
            if (change > 0) {  // hold a share that night only when the price rises
                total += change;
            }
        }
        return total;
    }
};
