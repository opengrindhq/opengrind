#include <string>
using namespace std;

class Solution {
public:
    bool isMatch(string s, string p) {
        int n = s.size(), m = p.size();
        int i = 0, j = 0, starJ = -1, starI = 0;
        while (i < n) {
            char letter = s[i];
            // Nothing is wanted once the pattern has run out, so the text left over counts as a mismatch.
            char want = j < m ? p[j] : '\0';
            if (want == '?' || want == letter) {
                i++;
                j++;
            } else if (want == '*') {
                starJ = j;
                starI = i;
                j++;
            } else if (starJ != -1) {
                j = starJ + 1;
                starI++;
                i = starI;
            } else {
                return false;
            }
        }
        while (j < m && p[j] == '*') {
            j++;
        }
        return j == m;
    }
};
