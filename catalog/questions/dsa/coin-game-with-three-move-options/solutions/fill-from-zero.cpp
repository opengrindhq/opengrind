#include <initializer_list>
#include <vector>
using namespace std;

class Solution {
public:
    int coinGameWinner(int n, int a, int b) {
        // wins[pile] says whether the player to move wins. With 0 coins there is no move, so that is a loss.
        vector<bool> wins(n + 1, false);
        for (int pile = 1; pile <= n; pile++) {
            bool win = false;
            for (int move : {1, a, b}) {
                int left = pile - move;
                if (left >= 0 && !wins[left]) {
                    win = true;
                    break;
                }
            }
            wins[pile] = win;
        }
        return wins[n] ? 1 : 0;
    }
};
