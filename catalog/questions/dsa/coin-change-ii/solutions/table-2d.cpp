#include <vector>
using namespace std;

class Solution {
public:
    int change(int amount, vector<int>& coins) {
        int n = coins.size();
        // ways[i][a]: combinations of the coins from i on that pay exactly a. Row n has no coins left.
        vector<vector<int>> ways(n + 1, vector<int>(amount + 1, 0));
        for (int i = 0; i <= n; i++) {
            ways[i][0] = 1;  // paying nothing: the empty combination
        }
        for (int i = n - 1; i >= 0; i--) {
            int coin = coins[i];
            for (int a = 1; a <= amount; a++) {
                int skip = ways[i + 1][a];  // never use coins[i]
                int use = 0;
                int rest = a - coin;
                if (rest >= 0) {
                    use = ways[i][rest];  // use it at least once; same row, so again is allowed
                }
                ways[i][a] = skip + use;
            }
        }
        return ways[0][amount];
    }
};
