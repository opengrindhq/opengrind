#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int getMaximumConsecutive(vector<int>& coins) {
        vector<int> sortedCoins(coins);
        sort(sortedCoins.begin(), sortedCoins.end());
        long long reach = 1;  // every amount below reach is makeable
        for (int c : sortedCoins) {
            if (c > reach) break;
            reach += c;
        }
        return (int)reach;
    }
};
