#include <initializer_list>
using namespace std;

class Solution {
public:
    int coinGameWinner(int n, int a, int b) {
        return wins(n, a, b) ? 1 : 0;
    }

private:
    // Does the player to move win from this many coins?
    bool wins(int pile, int a, int b) {
        for (int move : {1, a, b}) {
            int left = pile - move;
            if (left >= 0) {
                bool theirs = wins(left, a, b);  // does the other player win from what is left?
                bool good = !theirs;
                if (good) return true;
            }
        }
        return false;
    }
};
