#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int lengthOfLongestSubstring(string s) {
        vector<int> lastSeen(256, -1);
        int best = 0, left = 0;
        for (int right = 0; right < (int)s.size(); right++) {
            unsigned char ch = s[right];
            int old = lastSeen[ch]; // where this character was last, or -1 if it is new
            if (old >= left) {
                left = old + 1;
            }
            lastSeen[ch] = right;
            int length = right - left + 1;
            best = max(best, length);
        }
        return best;
    }
};
