#include <cctype>
#include <string>
using namespace std;

class Solution {
public:
    string convertLetters(string s) {
        int base = 'A';
        string parts;
        for (char ch : s) {
            string piece;
            if (isdigit((unsigned char)ch)) {
                piece = string(1, ch);
            } else {
                // The codes of A to Z follow each other, so the gap from A is the number of letters after A.
                int code = toupper((unsigned char)ch);
                int gap = code - base;
                int position = gap + 1;
                piece = to_string(position);
            }
            parts += piece;
        }
        return parts;
    }
};
