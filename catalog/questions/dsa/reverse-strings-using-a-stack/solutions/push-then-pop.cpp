#include <stack>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> reverseStrings(vector<string>& strings) {
        vector<string> result;
        for (const string& s : strings) {
            stack<char> stack;
            string out;
            for (char ch : s) stack.push(ch);
            while (!stack.empty()) {
                out += stack.top();
                stack.pop();
            }
            result.push_back(out);
        }
        return result;
    }
};
