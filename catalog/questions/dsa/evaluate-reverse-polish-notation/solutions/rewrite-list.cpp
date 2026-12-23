#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int evalRPN(vector<string>& tokens) {
        vector<string> rest = tokens;
        while (rest.size() > 1) {
            int at = 0;  // the first operator in what is left
            while (rest[at] != "+" && rest[at] != "-" && rest[at] != "*" && rest[at] != "/") at++;
            string op = rest[at];  // "operator" is a reserved word here
            long long left = stoll(rest[at - 2]), right = stoll(rest[at - 1]);
            long long result;
            if (op == "+") result = left + right;
            else if (op == "-") result = left - right;
            else if (op == "*") result = left * right;
            else result = left / right;  // C++ division truncates toward zero
            rest[at - 2] = to_string(result);  // one value takes the place of three tokens
            rest.erase(rest.begin() + at - 1, rest.begin() + at + 1);
        }
        return (int)stoll(rest[0]);
    }
};
