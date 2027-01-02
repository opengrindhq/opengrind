#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int maxActiveSectionsAfterTrade(string s) {
        int n = s.size();
        int best = count(s.begin(), s.end(), '1');
        for (int start = 0, end; start < n; start = end) {
            end = start;
            while (end < n && s[end] == s[start]) end++;
            // Only a run of 1s with a 0 on both sides can be turned off.
            if (s[start] == '0' || start == 0 || end == n) continue;
            string on = s;
            fill(on.begin() + start, on.begin() + end, '0');
            // The longest run of 0s is the best one to fill.
            int gapStart = 0, gapEnd = 0;
            for (int i = 0, j; i < n; i = j) {
                j = i;
                while (j < n && on[j] == on[i]) j++;
                if (on[i] == '0' && j - i > gapEnd - gapStart) {
                    gapStart = i;
                    gapEnd = j;
                }
            }
            fill(on.begin() + gapStart, on.begin() + gapEnd, '1');
            int total = count(on.begin(), on.end(), '1');
            best = max(best, total);
        }
        return best;
    }
};
