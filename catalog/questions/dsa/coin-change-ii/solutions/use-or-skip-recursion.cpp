#include <vector>
using namespace std;

class Solution {
public:
    int change(int amount, vector<int>& coins) {
        return count(coins, 0, amount);
    }

private:
    // Ways to pay `rest` with the coins from position i on.
    int count(const vector<int>& coins, int i, int rest) {
        if (rest == 0) {
            return 1;
        }
        if (i == (int)coins.size()) {
            return 0;
        }
        int coin = coins[i];
        int skip = count(coins, i + 1, rest);
        int use = 0;
        int left = rest - coin;
        if (left >= 0) {
            use = count(coins, i, left);  // stay on i: this coin may be used again
        }
        int ways = skip + use;
        return ways;
    }
};
