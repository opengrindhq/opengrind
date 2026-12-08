#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxProfit(vector<int>& prices) {
        const long long unreachable = -1000000000000000000LL;
        long long buy1 = unreachable, sell1 = 0, buy2 = unreachable, sell2 = 0;
        for (int price : prices) {
            buy1 = max(buy1, -(long long)price);
            sell1 = max(sell1, buy1 + price);
            buy2 = max(buy2, sell1 - price);
            sell2 = max(sell2, buy2 + price);
        }
        return (int)sell2;
    }
};
