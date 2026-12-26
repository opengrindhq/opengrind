#include <string>
using namespace std;

class Solution {
public:
    string modifyString(string s) {
        int n = s.size();
        for (int i = 0; i < n; i++) {
            if (s[i] != '?') continue;
            // The letter before is already final. If the character after is still a question mark, it rules out nothing.
            char left = i > 0 ? s[i - 1] : '?';
            char right = (i + 1 < n && s[i + 1] != '?') ? s[i + 1] : '?';
            for (char c : string("abc")) {
                if (c != left && c != right) {
                    s[i] = c;
                    break;
                }
            }
        }
        return s;
    }
};
