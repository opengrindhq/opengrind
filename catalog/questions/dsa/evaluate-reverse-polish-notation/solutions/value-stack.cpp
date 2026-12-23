#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int evalRPN(vector<string>& tokens) {
        vector<long long> values;  // finished values still waiting for an operator, the newest last
        for (const string& token : tokens) {
            if (token == "+" || token == "-" || token == "*" || token == "/") {
                long long right = values.back();  // finished last, so it is on top
                values.pop_back();
                long long left = values.back();
                values.pop_back();
                long long result;
                if (token == "+") result = left + right;
                else if (token == "-") result = left - right;
                else if (token == "*") result = left * right;
                else result = left / right;  // C++ division truncates toward zero
                values.push_back(result);
            } else {
                values.push_back(stoll(token));
            }
        }
        return (int)values.back();
    }
};
