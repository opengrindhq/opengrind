#include <vector>
using namespace std;

class Solution {
public:
    bool canAliceWin(vector<int>& nums) {
        bool canWin = false;
        for (bool takesSingles : {true, false}) {  // one game for each choice Alice has
            int alice = 0, bob = 0;
            for (int x : nums) {
                bool isSingle = x < 10;
                if (isSingle == takesSingles) {
                    alice += x;
                } else {
                    bob += x;
                }
            }
            if (alice > bob) {
                canWin = true;
            }
        }
        return canWin;
    }
};
