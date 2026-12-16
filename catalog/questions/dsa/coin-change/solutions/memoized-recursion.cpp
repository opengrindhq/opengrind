#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int coinChange(vector<int>& coins, int amount) {
        // amount + 1 coins is more than any real answer needs, so it marks "can't be paid".
        unreachable = amount + 1;
        // -1 marks a remainder not worked out yet.
        memo.assign(amount + 1, -1);
        memo[0] = 0;
        int result = fewest(coins, amount);
        return result == unreachable ? -1 : result;
    }

private:
    int unreachable = 0;
    vector<int> memo;

    int fewest(const vector<int>& coins, int rest) {
        if (memo[rest] != -1) {
            return memo[rest];
        }
        int best = unreachable;
        for (int coin : coins) {
            if (coin <= rest) {
                int left = rest - coin;
                int after = fewest(coins, left);  // coins still needed after this one
                int count = after + 1;
                best = min(best, count);
            }
        }
        // Cache unreachable remainders too, or they are explored again and again.
        memo[rest] = best;
        return best;
    }
};
