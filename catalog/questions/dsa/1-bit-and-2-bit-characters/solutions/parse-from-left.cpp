#include <vector>
using namespace std;

class Solution {
public:
    bool isOneBitCharacter(vector<int>& bits) {
        int last = (int)bits.size() - 1;
        int i = 0;  // where the next character starts
        while (i < last) {
            int length = 1 + bits[i];  // a 0 stands alone, a 1 takes the next bit too
            i += length;
        }
        return i == last;
    }
};
