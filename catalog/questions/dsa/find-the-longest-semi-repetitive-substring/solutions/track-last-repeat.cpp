#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int longestSemiRepetitiveSubstring(string s) {
        int best = 1, start = 0, lastRepeat = -1;
        for (int end = 1; end < (int)s.size(); end++) {
            if (s[end] == s[end - 1]) {
                if (lastRepeat != -1) {
                    // Two repeats is one too many: keep only the older repeat's second digit.
                    start = lastRepeat;
                }
                lastRepeat = end;
            }
            int length = end - start + 1;
            best = max(best, length);
        }
        return best;
    }
};
