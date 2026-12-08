#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    string processString(string s) {
        string result;
        for (char ch : s) {
            if (ch == '*') {
                if (!result.empty()) result.pop_back();
            } else if (ch == '#') {
                string copy = result;
                result += copy;
            } else if (ch == '%') {
                reverse(result.begin(), result.end());
            } else {
                result.push_back(ch);
            }
        }
        return result;
    }
};
