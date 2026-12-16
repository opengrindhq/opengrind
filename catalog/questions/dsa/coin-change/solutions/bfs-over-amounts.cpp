#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    int coinChange(vector<int>& coins, int amount) {
        if (amount == 0) {
            return 0;
        }
        vector<bool> seen(amount + 1, false);
        seen[amount] = true;
        queue<int> waiting;
        waiting.push(amount);
        int used = 0;
        while (!waiting.empty()) {
            used++;
            for (int k = (int)waiting.size(); k > 0; k--) {
                int rest = waiting.front();
                waiting.pop();
                for (int coin : coins) {
                    // coin <= rest first, so rest - coin never goes negative.
                    if (coin > rest) {
                        continue;
                    }
                    int left = rest - coin;
                    if (left == 0) {
                        return used;
                    }
                    if (!seen[left]) {
                        seen[left] = true;
                        waiting.push(left);
                    }
                }
            }
        }
        return -1;
    }
};
