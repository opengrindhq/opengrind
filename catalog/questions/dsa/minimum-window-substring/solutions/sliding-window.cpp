#include <climits>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string minWindow(string s, string t) {
        vector<int> need(128, 0);
        for (unsigned char ch : t) {
            need[ch]++;
        }
        int missing = t.size();
        int bestStart = 0, bestLen = INT_MAX, left = 0;
        for (int right = 0; right < (int)s.size(); right++) {
            unsigned char c = s[right];
            if (need[c] > 0) {
                missing--;
            }
            need[c]--;
            if (missing == 0) {
                while (need[(unsigned char)s[left]] < 0) {
                    need[(unsigned char)s[left]]++;
                    left++;
                }
                if (right - left + 1 < bestLen) {
                    bestLen = right - left + 1;
                    bestStart = left;
                }
                need[(unsigned char)s[left]]++;
                missing++;
                left++;
            }
        }
        return bestLen == INT_MAX ? "" : s.substr(bestStart, bestLen);
    }
};
