#include <cctype>
#include <string>
using namespace std;

class Solution {
public:
    string makeGood(string s) {
        bool changed = true;
        while (changed) {
            changed = false;
            for (int i = 0; i + 1 < (int)s.size(); i++) {
                if (s[i] != s[i + 1] && tolower(s[i]) == tolower(s[i + 1])) {
                    s = s.substr(0, i) + s.substr(i + 2);
                    changed = true;
                    break;
                }
            }
        }
        return s;
    }
};
