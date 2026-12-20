#include <string>
using namespace std;

class Solution {
    // Walk big once, matching the letters of small in order.
    bool isSubsequence(const string& small, const string& big) {
        size_t at = 0;
        for (char letter : big) {
            if (at < small.size() && small[at] == letter) {
                at++;
            }
        }
        return at == small.size();
    }

public:
    int longestCommonSubsequence(string text1, string text2) {
        int m = (int)text1.size();
        int best = 0;
        // Each bit of mask says whether that letter of text1 is kept.
        for (long long mask = 0; mask < (1LL << m); mask++) {
            string kept;
            for (int i = 0; i < m; i++) {
                if (mask >> i & 1) {
                    kept += text1[i];
                }
            }
            // Only a longer choice can beat best, so a shorter one is not checked.
            if ((int)kept.size() > best && isSubsequence(kept, text2)) {
                best = (int)kept.size();
            }
        }
        return best;
    }
};
