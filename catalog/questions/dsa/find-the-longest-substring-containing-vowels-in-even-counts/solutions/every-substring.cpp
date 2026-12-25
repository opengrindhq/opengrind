#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int findTheLongestSubstring(string s) {
        int best = 0;
        for (int start = 0; start < (int)s.size(); start++) {
            int state = 0;  // one bit per vowel: 1 when its count in this substring is odd
            for (int end = start; end < (int)s.size(); end++) {
                state ^= bitOf(s[end]);
                int length = end - start + 1;
                if (state == 0) best = max(best, length);
            }
        }
        return best;
    }

private:
    // A consonant has no bit, so it changes nothing.
    int bitOf(char letter) {
        return letter == 'a' ? 1 : letter == 'e' ? 2 : letter == 'i' ? 4 : letter == 'o' ? 8 : letter == 'u' ? 16 : 0;
    }
};
