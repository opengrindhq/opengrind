#include <string>
#include <algorithm>
using namespace std;

class Solution {
public:
    string toHex(int num) {
        if (num == 0) return "0";
        // Reading the bits as unsigned gives the 32-bit pattern of a negative number.
        unsigned int bits = static_cast<unsigned int>(num);
        string digits;
        while (bits > 0) {
            digits.push_back("0123456789abcdef"[bits % 16]);
            bits /= 16;
        }
        reverse(digits.begin(), digits.end());
        return digits;
    }
};
