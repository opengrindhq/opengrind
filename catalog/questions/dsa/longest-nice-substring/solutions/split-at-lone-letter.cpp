#include <cctype>
#include <string>
#include <unordered_set>
using namespace std;

class Solution {
public:
    string longestNiceSubstring(string s) {
        unordered_set<char> letters(s.begin(), s.end());
        for (int i = 0; i < (int)s.size(); i++) {
            char ch = s[i];
            char other = islower(ch) ? toupper(ch) : tolower(ch);
            bool lone = !letters.count(other);
            if (lone) {
                // No nice substring can contain this letter, so solve each side on its own.
                string left = longestNiceSubstring(s.substr(0, i));
                string right = longestNiceSubstring(s.substr(i + 1));
                return right.size() > left.size() ? right : left;
            }
        }
        return s;
    }
};
