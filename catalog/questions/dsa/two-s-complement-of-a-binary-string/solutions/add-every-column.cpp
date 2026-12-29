#include <string>
using namespace std;

class Solution {
public:
    string twosComplement(string& s) {
        string out = "";
        int carry = 1;  // the one to add
        for (int i = (int)s.size() - 1; i >= 0; i--) {
            int flipped = s[i] == '0' ? 1 : 0;
            int total = flipped + carry;
            int digit = total % 2;
            carry = total / 2;
            out = to_string(digit) + out;
        }
        return out;
    }
};
