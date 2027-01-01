#include <cctype>
#include <string>
using namespace std;

class Solution {
public:
    string alternatingCase(string s) {
        string out;
        int count = 0;  // letters passed so far
        for (int i = 0; i < (int)s.size(); i++) {
            unsigned char ch = s[i];
            if (isalpha(ch)) {
                int turn = count % 2;  // 0: lowercase, 1: uppercase
                out += (char)(turn == 0 ? tolower(ch) : toupper(ch));
                count++;
            } else {
                out += (char)ch;
            }
        }
        return out;
    }
};
