#include <string>
using namespace std;

class Solution {
public:
    int commonDigit(int a, int b, int c) {
        string digitsA = to_string(a), digitsB = to_string(b), digitsC = to_string(c);
        for (char digit : digitsA) { // the answer must be a digit of a
            int placeB = (int)digitsB.find(digit); // -1 when it isn't there
            int placeC = (int)digitsC.find(digit);
            if (placeB >= 0 && placeC >= 0) return digit - '0';
        }
        return -1;
    }
};
