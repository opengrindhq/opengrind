#include <string>
using namespace std;

class Solution {
public:
    bool isNumber(string s) {
        bool seenDigit = false, seenDot = false, seenExp = false;
        for (size_t i = 0; i < s.size(); i++) {
            char ch = s[i];
            if (ch >= '0' && ch <= '9') {
                seenDigit = true;
            } else if (ch == '+' || ch == '-') {
                // A sign is only allowed first, or straight after the exponent letter.
                if (i != 0 && s[i - 1] != 'e' && s[i - 1] != 'E') return false;
            } else if (ch == 'e' || ch == 'E') {
                // The exponent needs a number in front of it, and there can be only one.
                if (seenExp || !seenDigit) return false;
                seenExp = true;
                seenDigit = false;  // the exponent itself needs digits
            } else if (ch == '.') {
                // One dot, and never inside the exponent.
                if (seenDot || seenExp) return false;
                seenDot = true;
            } else {
                return false;
            }
        }
        return seenDigit;
    }
};
