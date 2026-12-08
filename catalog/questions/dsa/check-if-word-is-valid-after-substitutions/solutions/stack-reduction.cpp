#include <string>
using namespace std;

class Solution {
public:
    bool isValid(string s) {
        string stack;
        for (char ch : s) {
            stack.push_back(ch);
            size_t n = stack.size();
            if (n >= 3 && stack[n - 3] == 'a' && stack[n - 2] == 'b' && stack[n - 1] == 'c') {
                stack.resize(n - 3);
            }
        }
        return stack.empty();
    }
};
