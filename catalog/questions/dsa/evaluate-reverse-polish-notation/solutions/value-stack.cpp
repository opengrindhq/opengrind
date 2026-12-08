#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int evalRPN(vector<string>& tokens) {
        vector<long long> values;
        for (const string& t : tokens) {
            if (t == "+" || t == "-" || t == "*" || t == "/") {
                long long b = values.back();
                values.pop_back();
                long long a = values.back();
                values.pop_back();
                if (t == "+") values.push_back(a + b);
                else if (t == "-") values.push_back(a - b);
                else if (t == "*") values.push_back(a * b);
                else values.push_back(a / b);  // C++ division truncates toward zero
            } else {
                values.push_back(stoll(t));
            }
        }
        return (int)values.back();
    }
};
