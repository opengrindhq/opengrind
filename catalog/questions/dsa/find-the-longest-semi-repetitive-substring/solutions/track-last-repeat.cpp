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
                    // The older repeat must leave the window before the newer one can stay.
                    start = lastRepeat;
                }
                lastRepeat = end;
            }
            best = max(best, end - start + 1);
        }
        return best;
    }
};
