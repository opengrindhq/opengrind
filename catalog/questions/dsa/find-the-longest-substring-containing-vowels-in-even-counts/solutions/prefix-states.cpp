#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int findTheLongestSubstring(string s) {
        vector<int> firstSeen(32, -1);  // state -> the shortest prefix that has it
        firstSeen[0] = 0;               // the empty prefix has state 0
        int state = 0;                  // one bit per vowel: 1 when its count so far is odd
        int best = 0;
        for (int position = 1; position <= (int)s.size(); position++) {
            state ^= bitOf(s[position - 1]);
            if (firstSeen[state] >= 0) {
                int before = firstSeen[state];
                int length = position - before;
                best = max(best, length);
            } else {
                firstSeen[state] = position;  // only the first, never a later one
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
