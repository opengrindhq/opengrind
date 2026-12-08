#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool redundantBrackets(string s) {
        vector<char> stack;
        for (char c : s) {
            if (c != ')') {
                stack.push_back(c);
                continue;
            }
            bool hasOp = false;
            while (stack.back() != '(') {
                char top = stack.back();
                stack.pop_back();
                if (top == '+' || top == '-' || top == '*' || top == '/') hasOp = true;
            }
            stack.pop_back();
            if (!hasOp) return true;
            stack.push_back('x');
        }
        return false;
    }
};
