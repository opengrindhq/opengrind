#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string removeDuplicateLetters(string s) {
        vector<int> last(26, 0);
        for (int i = 0; i < (int)s.size(); i++) {
            last[s[i] - 'a'] = i;
        }
        vector<bool> onStack(26, false);
        string out;
        for (int i = 0; i < (int)s.size(); i++) {
            int c = s[i] - 'a';
            if (onStack[c]) {
                continue;
            }
            while (!out.empty() && out.back() > s[i] && last[out.back() - 'a'] > i) {
                onStack[out.back() - 'a'] = false;
                out.pop_back();
            }
            out.push_back(s[i]);
            onStack[c] = true;
        }
        return out;
    }
};
