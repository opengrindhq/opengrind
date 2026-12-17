#include <climits>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string minWindow(string s, string t) {
        int bestStart = 0, bestLen = INT_MAX;
        for (int start = 0; start < (int)s.size(); start++) {
            vector<int> need(128, 0); // above zero: copies this piece still lacks
            for (unsigned char ch : t) {
                need[ch]++;
            }
            int missing = t.size();
            for (int end = start; end < (int)s.size(); end++) {
                unsigned char ch = s[end];
                if (need[ch] > 0) {
                    missing--;
                }
                need[ch]--;
                if (missing == 0) {
                    // The first complete end is the shortest piece for this start.
                    int length = end - start + 1;
                    if (length < bestLen) {
                        bestStart = start;
                        bestLen = length;
                    }
                    break;
                }
            }
        }
        return bestLen == INT_MAX ? "" : s.substr(bestStart, bestLen);
    }
};
