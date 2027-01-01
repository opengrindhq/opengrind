#include <cctype>
#include <string>
using namespace std;

class Solution {
public:
    string greatestLetter(string s) {
        string best = "";
        for (int i = 0; i < (int)s.size(); i++) {
            string upper(1, (char)toupper(s[i]));
            char other = isupper(s[i]) ? (char)tolower(s[i]) : upper[0];
            size_t at = s.find(other);
            if (at != string::npos && upper > best) best = upper;
        }
        return best;
    }
};
