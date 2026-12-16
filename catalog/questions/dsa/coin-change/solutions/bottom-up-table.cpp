#include <vector>
using namespace std;

class Solution {
public:
    int coinChange(vector<int>& coins, int amount) {
        // amount + 1 coins is more than any real answer needs, so it marks "can't be paid".
        int unreachable = amount + 1;
        vector<int> best(amount + 1, unreachable);
        best[0] = 0;
        for (int total = 1; total <= amount; total++) {
            int fewest = unreachable;
            for (int coin : coins) {
                // coin <= total first, so total - coin never overflows or goes negative.
                if (coin <= total) {
                    int left = total - coin;
                    fewest = min(fewest, best[left] + 1);
                }
            }
            best[total] = fewest;
        }
        return best[amount] == unreachable ? -1 : best[amount];
    }
};
