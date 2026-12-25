#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string reverseParentheses(string s) {
        vector<string> stack(1);
        for (char ch : s) {
            if (ch == '(') {
                stack.push_back("");
            } else if (ch == ')') {
                string done = stack.back();
                stack.pop_back();
                reverse(done.begin(), done.end());
                stack.back() += done;
            } else {
                stack.back().push_back(ch);
            }
        }
        return stack[0];
    }
};
