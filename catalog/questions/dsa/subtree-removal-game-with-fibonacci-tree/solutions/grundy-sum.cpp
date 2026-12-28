#include <vector>
using namespace std;

class Solution {
public:
    bool canAliceWin(int n) {
        if (n == 1) return false;
        // value[k] is the game value of an order k tree hanging from its parent. An empty tree has value 0.
        vector<int> value(n);
        value[1] = 1;
        for (int k = 2; k < n; k++) {
            int left = value[k - 2], right = value[k - 1];
            int balance = left ^ right;
            value[k] = 1 + balance;
        }
        // The top node of the whole tree is never worth deleting, so only its two sides count.
        int left = value[n - 2], right = value[n - 1];
        int balance = left ^ right;
        bool aliceWins = balance != 0;
        return aliceWins;
    }
};
