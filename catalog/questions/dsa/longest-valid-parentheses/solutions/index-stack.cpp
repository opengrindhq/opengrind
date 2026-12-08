#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int longestValidParentheses(string s) {
        int best = 0;
        vector<int> stack = {-1};
        for (int i = 0; i < (int)s.size(); i++) {
            if (s[i] == '(') {
                stack.push_back(i);
            } else {
                stack.pop_back();
                if (stack.empty()) stack.push_back(i);
                else best = max(best, i - stack.back());
            }
        }
        return best;
    }
};
