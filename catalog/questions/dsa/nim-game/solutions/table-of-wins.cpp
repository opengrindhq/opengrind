#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    bool canWinNim(int n) {
        vector<bool> wins = {false};  // facing 0 stones: the other player just took the last one
        for (int pile = 1; pile <= n; pile++) {
            bool win = false;
            for (int take = 1; take <= min(pile, 3); take++) {
                int left = pile - take;
                if (!wins[left]) {
                    win = true;
                    break;
                }
            }
            wins.push_back(win);
        }
        return wins[n];
    }
};
