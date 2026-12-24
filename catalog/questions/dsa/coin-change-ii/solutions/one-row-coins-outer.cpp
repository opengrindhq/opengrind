#include <vector>
using namespace std;

class Solution {
public:
    int change(int amount, vector<int>& coins) {
        // ways[a]: combinations of the coins handled so far that pay exactly a.
        vector<int> ways(amount + 1, 0);
        ways[0] = 1;  // the empty combination
        for (int coin : coins) {
            // Upward, so ways[rest] already counts combinations that use this coin.
            for (int a = coin; a <= amount; a++) {
                int rest = a - coin;
                int skip = ways[a];  // combinations without this coin
                int use = ways[rest];  // combinations that use it at least once
                ways[a] = skip + use;
            }
        }
        return ways[amount];
    }
};
