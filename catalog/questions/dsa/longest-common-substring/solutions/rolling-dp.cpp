#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int longestCommonSubstring(string str1, string str2) {
        int n = str1.size(), m = str2.size();
        int best = 0;
        // prev[j]: the length of the shared run ending at letter i - 1 of str1 and letter j of str2.
        vector<int> prev(m + 1, 0), cur(m + 1, 0);
        for (int i = 1; i <= n; i++) {
            char a = str1[i - 1];
            for (int j = 1; j <= m; j++) {
                char b = str2[j - 1];
                int before = prev[j - 1];  // the run ending one letter earlier in both strings
                if (a == b) {
                    cur[j] = before + 1;
                    best = max(best, cur[j]);
                } else {
                    cur[j] = 0;  // no shared run ends at two different letters
                }
            }
            swap(prev, cur);  // the old row is overwritten on the next pass
        }
        return best;
    }
};
