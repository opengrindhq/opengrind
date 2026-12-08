#include <vector>
using namespace std;

class Solution {
public:
    int change(int amount, vector<int>& coins) {
        // ways[a]: combinations of the coins handled so far that pay exactly a.
        vector<int> ways(amount + 1, 0);
        ways[0] = 1;  // the empty combination
        for (int coin : coins) {
            // Upward, so ways[a - coin] already counts combinations that use this coin.
            for (int a = coin; a <= amount; a++) {
                ways[a] += ways[a - coin];
            }
        }
        return ways[amount];
    }
};
