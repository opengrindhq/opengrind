#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string minRemoveToMakeValid(string s) {
        vector<bool> drop(s.size(), false);
        int balance = 0;  // open brackets seen and not yet closed
        // Left to right: a closing bracket that finds none waiting has no partner, so drop it.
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
        int extra = balance;  // opening brackets that are too many
        // Right to left: drop that many, rightmost first.
        for (int i = (int)s.size() - 1; i >= 0 && extra > 0; i--) {
            if (s[i] == '(') {
                drop[i] = true;
                extra--;
            }
        }
        string out;
        for (size_t i = 0; i < s.size(); i++) {
            if (!drop[i]) out += s[i];
        }
        return out;
    }
};
