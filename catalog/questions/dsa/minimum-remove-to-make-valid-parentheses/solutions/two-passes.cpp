#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string minRemoveToMakeValid(string s) {
        vector<bool> drop(s.size(), false);
        int balance = 0;  // open brackets seen and not yet closed
        // Left to right: a closing bracket with no open bracket before it can never match, so it goes.
        for (size_t i = 0; i < s.size(); i++) {
            if (s[i] == '(') {
                balance++;
            } else if (s[i] == ')') {
                if (balance == 0) {
                    drop[i] = true;
                } else {
                    balance--;
                }
            }
        }
        // Right to left: whatever opening brackets are still unmatched go, rightmost first.
        for (int i = (int)s.size() - 1; i >= 0 && balance > 0; i--) {
            if (s[i] == '(') {
                drop[i] = true;
                balance--;
            }
        }
        string out;
        for (size_t i = 0; i < s.size(); i++) {
            if (!drop[i]) out += s[i];
        }
        return out;
    }
};
