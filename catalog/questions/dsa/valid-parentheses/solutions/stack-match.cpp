#include <stack>
#include <string>
using namespace std;

class Solution {
public:
    bool isValid(string s) {
        stack<char> pile;
        for (char c : s) {
            if (c == ')' || c == ']' || c == '}') {
                char opener = c == ')' ? '(' : (c == ']' ? '[' : '{');
                if (pile.empty() || pile.top() != opener) {
                    return false;
                }
                pile.pop();
            } else {
                pile.push(c);
            }
        }
        return pile.empty();
    }
};
