#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    NestedInteger deserialize(string s) {
        if (s[0] != '[') return NestedInteger(stoi(s));
        vector<NestedInteger> stack;
        NestedInteger result;
        string num;
        for (char ch : s) {
            if (ch == '[') {
                stack.push_back(NestedInteger());
            } else if (ch == ']' || ch == ',') {
                if (!num.empty()) {
                    stack.back().add(NestedInteger(stoi(num)));
                    num.clear();
                }
                if (ch == ']') {
                    NestedInteger done = stack.back();
                    stack.pop_back();
                    if (stack.empty()) result = done;
                    else stack.back().add(done);
                }
            } else {
                num += ch;
            }
        }
        return result;
    }
};
