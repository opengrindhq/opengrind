#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string minWindowSubsequence(string s1, string s2) {
        int n = s1.size(), m = s2.size();
        // best[j]: the latest start in s1 of a match of the first j letters of s2, or -1 if none yet.
        vector<int> best(m + 1, -1);
        int bestLen = -1, bestStart = -1;
        for (int i = 0; i < n; i++) {
            best[0] = i;
            // Go backwards so best[j - 1] still holds the value from before this letter.
            for (int j = m; j >= 1; j--) {
                if (s1[i] != s2[j - 1] || best[j - 1] < 0) continue;
                if (j == m) {
                    int start = best[m - 1], len = i - start + 1;
                    if (bestLen < 0 || len < bestLen || (len == bestLen && start < bestStart)) {
                        bestLen = len;
                        bestStart = start;
                    }
                }
                best[j] = max(best[j], best[j - 1]);
            }
        }
        return bestLen < 0 ? "" : s1.substr(bestStart, bestLen);
    }
};
