#include <cctype>
#include <string>
using namespace std;

class Solution {
public:
    string convertLetters(string s) {
        string out;
        for (char ch : s) {
            if (isdigit((unsigned char)ch)) {
                out += ch;
            } else {
                out += to_string(toupper((unsigned char)ch) - 'A' + 1);
            }
        }
        return out;
    }
};
