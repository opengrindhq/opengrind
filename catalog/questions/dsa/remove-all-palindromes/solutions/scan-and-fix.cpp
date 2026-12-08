#include <string>
using namespace std;

class Solution {
public:
    int minReplacements(string s) {
        string out;
        int changes = 0;
        int n = (int)s.size();
        for (int i = 0; i < n; i++) {
            char ch = s[i];
            int m = (int)out.size();
            char prev1 = m >= 1 ? out[m - 1] : 0;
            char prev2 = m >= 2 ? out[m - 2] : 0;
            if (ch == prev1 || ch == prev2) {
                changes++;
                char next1 = i + 1 < n ? s[i + 1] : 0;
                char next2 = i + 2 < n ? s[i + 2] : 0;
                char pick = 'a';
                while (pick == prev1 || pick == prev2 || pick == next1 || pick == next2) pick++;
                ch = pick;
            }
            out.push_back(ch);
        }
        return changes;
    }
};
