#include <string>
using namespace std;

class Solution {
public:
    string longestRepeatApart(string s) {
        int n = s.size();
        int bestLen = 0, bestStart = 0;
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                int gap = j - i;
                int k = 0;
                // Stop at the gap: one more letter and the first copy would run into the second.
                while (k < gap && j + k < n && s[i + k] == s[j + k]) k++;
                if (k > bestLen) {
                    bestLen = k;
                    bestStart = i;
                }
            }
        }
        return bestLen > 0 ? s.substr(bestStart, bestLen) : string("-1");
    }
};
