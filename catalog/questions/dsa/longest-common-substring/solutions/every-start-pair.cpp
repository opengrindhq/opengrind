#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int longestCommonSubstring(string str1, string str2) {
        int n = str1.size(), m = str2.size();
        int best = 0;
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < m; j++) {
                int k = 0;  // letters matched side by side from i and j
                while (i + k < n && j + k < m && str1[i + k] == str2[j + k]) {
                    k++;
                }
                best = max(best, k);
            }
        }
        return best;
    }
};
