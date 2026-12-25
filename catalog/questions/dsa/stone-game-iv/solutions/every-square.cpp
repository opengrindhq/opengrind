#include <cmath>
#include <vector>
using namespace std;

class Solution {
public:
    bool winnerSquareGame(int n) {
        vector<bool> wins(n + 1, false);
        for (int i = 1; i <= n; i++) {
            // Tries every number of stones from 1 to i, and keeps the ones that are perfect squares.
            bool win = false;
            for (int k = 1; k <= i; k++) {
                int root = (int)sqrt((double)k);
                if (root * root == k) {
                    int left = i - k;
                    if (!wins[left]) {
                        win = true;
                    }
                }
            }
            wins[i] = win;
        }
        return wins[n];
    }
};
