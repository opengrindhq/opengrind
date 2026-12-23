#include <string>
using namespace std;

class Solution {
public:
    int numJewelsInStones(string jewels, string stones) {
        int count = 0;
        for (int i = 0; i < (int)stones.size(); i++) {
            char stone = stones[i];
            for (int j = 0; j < (int)jewels.size(); j++) {
                char jewel = jewels[j];
                if (jewel == stone) {
                    count++;
                    break;  // a stone counts once, so stop at its match
                }
            }
        }
        return count;
    }
};
