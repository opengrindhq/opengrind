#include <string>
using namespace std;

class Solution {
public:
    int scoreOfParentheses(string s) {
        int score = 0, depth = 0;
        for (size_t i = 0; i < s.size(); i++) {
            if (s[i] == '(') {
                depth++;
            } else {
                depth--;
                if (s[i - 1] == '(') score += 1 << depth;
            }
        }
        return score;
    }
};
