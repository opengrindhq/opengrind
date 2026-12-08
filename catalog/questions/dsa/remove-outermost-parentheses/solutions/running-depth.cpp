#include <string>
using namespace std;

class Solution {
public:
    string removeOuterParentheses(string s) {
        string out;
        int depth = 0;
        for (char c : s) {
            if (c == '(') {
                if (depth > 0) out += c;
                depth++;
            } else {
                depth--;
                if (depth > 0) out += c;
            }
        }
        return out;
    }
};
