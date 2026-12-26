#include <string>
#include <algorithm>
using namespace std;

class Solution {
public:
    string toHex(int num) {
        if (num == 0) return "0";
        // Read as unsigned, a negative number becomes the positive number with the same 32 bits.
        unsigned int pattern = static_cast<unsigned int>(num);
        string digits;
        while (pattern > 0) {
            unsigned int value = pattern % 16;  // left over once the full sixteens are taken out
            char digit = "0123456789abcdef"[value];
            digits.push_back(digit);
            pattern /= 16;  // the full sixteens hold all the other digits
        }
        reverse(digits.begin(), digits.end());
        return digits;
    }
};
