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
            int most = coins / price; // how many bars the coins cover at this price
            int affordable = min(counts[price], most);
            int spend = affordable * price;
            bought += affordable;
            coins -= spend;
            if (affordable < counts[price]) break; // the coins left are below this price
        }
        return bought;
    }
};
