#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxProfit(vector<int>& prices) {
        int lowest = prices[0];
        int best = 0;
        for (int price : prices) {
            lowest = min(lowest, price);
            int profit = price - lowest; // the best trade that sells today
            best = max(best, profit);
        }
        return best;
    }
};
