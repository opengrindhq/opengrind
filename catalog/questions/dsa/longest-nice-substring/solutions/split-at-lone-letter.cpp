#include <cctype>
#include <string>
using namespace std;

class Solution {
public:
    string longestNiceSubstring(string s) {
        bool present[128] = {false};
        for (char c : s) present[(unsigned char)c] = true;
        for (size_t i = 0; i < s.size(); i++) {
            unsigned char c = s[i];
            unsigned char other = islower(c) ? toupper(c) : tolower(c);
            if (!present[other]) {
                string left = longestNiceSubstring(s.substr(0, i));
                string right = longestNiceSubstring(s.substr(i + 1));
                return right.size() > left.size() ? right : left;
            }
        }
        return s;
    }
};
