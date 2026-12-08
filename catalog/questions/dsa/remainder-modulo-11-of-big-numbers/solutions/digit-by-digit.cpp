#include <string>
using namespace std;

class Solution {
public:
    int remainderByEleven(string number) {
        int remainder = 0;
        for (char digit : number) {
            remainder = (remainder * 10 + (digit - '0')) % 11;
        }
        return remainder;
    }
};
