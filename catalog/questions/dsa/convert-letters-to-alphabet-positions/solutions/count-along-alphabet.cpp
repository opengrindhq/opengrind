#include <cctype>
#include <string>
using namespace std;

class Solution {
public:
    string convertLetters(string s) {
        const string alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        string parts;
        for (char ch : s) {
            string piece;
            if (isdigit((unsigned char)ch)) {
                piece = string(1, ch);
            } else {
                char letter = (char)toupper((unsigned char)ch);
                int position = 0;
                for (char other : alphabet) {
                    position++;
                    if (other == letter) break;
                }
                piece = to_string(position);
            }
            parts += piece;
        }
        return parts;
    }
};
