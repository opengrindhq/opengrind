#include <vector>
using namespace std;

class Solution {
public:
    bool winnerSquareGame(int n) {
        vector<bool> wins(n + 1, false);
        for (int i = 1; i <= n; i++) {
            for (int s = 1; s * s <= i; s++) {
                if (!wins[i - s * s]) {
                    wins[i] = true;
                    break;
                }
            }
        }
        return wins[n];
    }
};
