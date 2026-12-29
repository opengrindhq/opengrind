#include <vector>
using namespace std;

class Solution {
public:
    long long getDescentPeriods(vector<int>& prices) {
        long long total = 0;
        long long run = 0;
        for (size_t i = 0; i < prices.size(); i++) {
            int price = prices[i];
            if (i > 0 && prices[i - 1] - price == 1) {
                run++;
            } else {
                run = 1;
            }
            total += run;
        }
        return total;
    }
};
