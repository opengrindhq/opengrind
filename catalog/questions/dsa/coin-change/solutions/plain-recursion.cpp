#include <vector>
using namespace std;

class Solution {
public:
    int coinChange(vector<int>& coins, int amount) {
        return fewest(coins, amount);
    }

private:
    // Fewest coins that pay exactly `rest`, or -1 if it can't be paid.
    int fewest(const vector<int>& coins, int rest) {
        if (rest == 0) {
            return 0;
        }
        int best = -1;
        for (int coin : coins) {
            if (coin <= rest) {
                int left = rest - coin;
                int after = fewest(coins, left);  // coins still needed after this one
                if (after != -1) {
                    int count = after + 1;
                    if (best == -1 || count < best) {
                        best = count;
                    }
                }
            }
        }
        return best;
    }
};
