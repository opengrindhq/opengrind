#include <string>
using namespace std;

class Solution {
public:
    string replaceDigits(string s) {
        string chars = s;
        for (size_t i = 1; i < chars.size(); i += 2) {
            // Letters are never written over, so the letter before a digit is always the one from s.
            char letter = chars[i - 1];
            int shift = chars[i] - '0';
            char moved = (char)(letter + shift);
            chars[i] = moved;
        }
        return chars;
    }
};
