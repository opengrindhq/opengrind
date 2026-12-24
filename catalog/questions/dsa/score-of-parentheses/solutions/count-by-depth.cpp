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
                if (s[i - 1] == '(') {
                    int worth = 1 << depth;  // doubled once for each pair still open around it
                    score += worth;
                }
            }
        }
        return score;
    }
};
