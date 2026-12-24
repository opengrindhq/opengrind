#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int longestValidParentheses(string s) {
        int best = 0;
        vector<int> stack = {-1}; // positions with no partner yet; -1 is the place just before the string
        for (int i = 0; i < (int)s.size(); i++) {
            if (s[i] == '(') {
                stack.push_back(i);
            } else {
                stack.pop_back();
                if (stack.empty()) {
                    // This ')' has no partner, so no later piece can start before it.
                    stack.push_back(i);
                } else {
                    int edge = stack.back(); // the last bracket with no partner
                    int length = i - edge;
                    best = max(best, length);
                }
            }
        }
        return best;
    }
};
