#include <vector>
using namespace std;

class Solution {
public:
    long long getDescentPeriods(vector<int>& prices) {
        long long total = 0;
        for (size_t i = 0; i < prices.size(); i++) {
            size_t j = i + 1;
            while (j < prices.size() && prices[j - 1] - prices[j] == 1) {
                j++;
            }
            long long found = j - i;
            total += found;
        }
        return total;
    }
};
