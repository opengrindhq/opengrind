#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxIceCream(vector<int>& costs, int coins) {
        int highest = *max_element(costs.begin(), costs.end());
        vector<int> counts(highest + 1, 0);
        for (int price : costs) counts[price]++;
        int bought = 0;
        for (int price = 1; price <= highest; price++) {
            int affordable = min(counts[price], coins / price);
            bought += affordable;
            coins -= affordable * price;
            if (affordable < counts[price]) break;
        }
        return bought;
    }
};
