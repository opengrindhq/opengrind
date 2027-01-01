#include <cctype>
#include <string>
using namespace std;

class Solution {
public:
    string alternatingCase(string s) {
        string out;
        for (int i = 0; i < (int)s.size(); i++) {
            unsigned char ch = s[i];
            int before = 0;  // letters before position i, counted again each time
            for (int j = 0; j < i; j++) {
                if (isalpha((unsigned char)s[j])) before++;
            }
            if (isalpha(ch)) {
                int turn = before % 2;  // 0: lowercase, 1: uppercase
                out += (char)(turn == 0 ? tolower(ch) : toupper(ch));
            } else {
                out += (char)ch;
            }
        }
        return out;
    }
};
