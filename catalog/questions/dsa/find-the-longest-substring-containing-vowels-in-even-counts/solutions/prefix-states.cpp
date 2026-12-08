#include <string>
#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    int findTheLongestSubstring(string s) {
        vector<int> firstSeen(32, -1);
        firstSeen[0] = 0;
        int state = 0, best = 0;
        for (int position = 1; position <= (int)s.size(); position++) {
            char c = s[position - 1];
            int bit = c == 'a' ? 1 : c == 'e' ? 2 : c == 'i' ? 4 : c == 'o' ? 8 : c == 'u' ? 16 : 0;
            state ^= bit;
            if (firstSeen[state] >= 0) {
                best = max(best, position - firstSeen[state]);
            } else {
                firstSeen[state] = position;
            }
        }
        return best;
    }
};
