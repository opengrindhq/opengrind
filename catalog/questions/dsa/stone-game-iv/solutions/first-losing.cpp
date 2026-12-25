#include <vector>
using namespace std;

class Solution {
public:
    bool winnerSquareGame(int n) {
        vector<bool> wins(n + 1, false);
        for (int i = 1; i <= n; i++) {
            bool win = false;
            for (int s = 1; s * s <= i; s++) {
                int sq = s * s;
                int left = i - sq;
                if (!wins[left]) {
                    win = true;
                    break;
                }
            }
            wins[i] = win;
        }
        return wins[n];
    }
};
