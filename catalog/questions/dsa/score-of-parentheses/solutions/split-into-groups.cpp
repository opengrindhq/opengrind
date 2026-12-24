#include <string>
using namespace std;

class Solution {
public:
    int scoreOfParentheses(string s) {
        int total = 0, depth = 0, start = 0;
        for (int i = 0; i < (int)s.size(); i++) {
            depth += s[i] == '(' ? 1 : -1;
            if (depth == 0) {  // the group that began at start ends here
                string inner = s.substr(start + 1, i - start - 1);
                int worth = inner.empty() ? 1 : 2 * scoreOfParentheses(inner);
                total += worth;
                start = i + 1;
            }
        }
        return total;
    }
};
