#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxIceCream(vector<int>& costs, int coins) {
        vector<int> prices(costs);
        sort(prices.begin(), prices.end());
        int bought = 0;
        for (int price : prices) {
            if (price > coins) break; // every later bar costs at least as much
            coins -= price;
            bought++;
        }
        return bought;
    }
};
