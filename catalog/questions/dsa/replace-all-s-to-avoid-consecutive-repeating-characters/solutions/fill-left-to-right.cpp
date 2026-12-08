#include <string>
using namespace std;

class Solution {
public:
    string modifyString(string s) {
        int n = s.size();
        for (int i = 0; i < n; i++) {
            if (s[i] != '?') continue;
            // Letters that the neighbours rule out. A question mark on the right is not chosen yet.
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
