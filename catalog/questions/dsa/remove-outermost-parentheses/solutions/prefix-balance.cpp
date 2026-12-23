#include <string>
using namespace std;

class Solution {
public:
    string removeOuterParentheses(string s) {
        string out;
        for (int i = 0; i < (int)s.size(); i++) {
            char c = s[i];
            int before = 0;
            for (int j = 0; j < i; j++) before += s[j] == '(' ? 1 : -1;
            int after = before + (c == '(' ? 1 : -1);
            if ((c == '(' && before > 0) || (c == ')' && after > 0)) out += c;
        }
        return out;
    }
};
