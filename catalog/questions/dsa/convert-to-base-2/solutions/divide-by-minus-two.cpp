#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    string baseNeg2(int n) {
        if (n == 0) return "0";
        string digits;
        while (n != 0) {
            int bit = n & 1;
            digits += char('0' + bit);
            int rest = n - bit;
            n = rest / -2;
        }
        reverse(digits.begin(), digits.end());
        return digits;
    }
};
