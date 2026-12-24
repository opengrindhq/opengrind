#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string removeDuplicateLetters(const string& s) {
        vector<int> last(26, -1);  // where each letter appears for the last time
        for (int i = 0; i < (int)s.size(); i++) {
            last[s[i] - 'a'] = i;
        }
        string stack;  // the answer so far
        vector<bool> onStack(26, false);
        for (int i = 0; i < (int)s.size(); i++) {
            char ch = s[i];
            if (onStack[ch - 'a']) {
                continue;
            }
            // A bigger letter makes room only if a copy of it is still ahead.
            while (!stack.empty() && stack.back() > ch && last[stack.back() - 'a'] > i) {
                char popped = stack.back();
                stack.pop_back();
                onStack[popped - 'a'] = false;
            }
            stack.push_back(ch);
            onStack[ch - 'a'] = true;
        }
        return stack;
    }
};
