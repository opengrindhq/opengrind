#include <vector>
using namespace std;

class Solution {
public:
    int flipBits(int num, vector<int>& positions) {
        int result = num;
        for (int p : positions) {
            int mask = 1 << (p - 1);  // a single 1, at position p
            int flipped = result ^ mask;
            result = flipped;
        }
        return result;
    }
};
