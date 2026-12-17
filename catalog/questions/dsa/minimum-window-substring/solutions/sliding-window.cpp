#include <climits>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string minWindow(string s, string t) {
        vector<int> need(128, 0); // above zero: copies the window still owes; below zero: spare copies in it
        for (unsigned char ch : t) {
            need[ch]++;
        }
        int missing = t.size();
        int bestStart = 0, bestLen = INT_MAX, left = 0;
        for (int right = 0; right < (int)s.size(); right++) {
            unsigned char ch = s[right];
            if (need[ch] > 0) {
                missing--;
            }
            need[ch]--;
            if (missing == 0) {
                // Drop spare letters from the left while the window still holds everything.
                while (need[(unsigned char)s[left]] < 0) {
                    unsigned char spare = s[left];
                    need[spare]++;
                    left++;
                }
                int length = right - left + 1;
                if (length < bestLen) {
                    bestStart = left;
                    bestLen = length;
                }
                // Give up one needed letter, so the window is incomplete again.
                unsigned char dropped = s[left];
                need[dropped]++;
                missing++;
                left++;
            }
        }
        return bestLen == INT_MAX ? "" : s.substr(bestStart, bestLen);
    }
};
