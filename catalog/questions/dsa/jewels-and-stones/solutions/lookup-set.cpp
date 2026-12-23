#include <string>
#include <unordered_set>
using namespace std;

class Solution {
public:
    int numJewelsInStones(string jewels, string stones) {
        int count = 0;
        unordered_set<char> jewelTypes;
        for (char jewel : jewels) {
            jewelTypes.insert(jewel);
        }
        for (int i = 0; i < (int)stones.size(); i++) {
            char stone = stones[i];
            if (jewelTypes.count(stone)) {
                count++;
            }
        }
        return count;
    }
};
