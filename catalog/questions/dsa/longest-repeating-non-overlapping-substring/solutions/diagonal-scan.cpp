#include <string>
#include <algorithm>
using namespace std;

class Solution {
public:
    string longestRepeatApart(string s) {
        int n = s.size();
        int bestLen = 0, bestStart = 0;
        for (int d = 1; d < n; d++) {
            int run = 0;
            for (int i = 0; i < n - d; i++) {
                if (s[i] == s[i + d]) {
                    run++;
                    int k = min(run, d);
                    if (k > bestLen) {
                        bestLen = k;
                        bestStart = i - k + 1;
                    }
                } else {
                    run = 0;
                }
            }
        }
        return bestLen > 0 ? s.substr(bestStart, bestLen) : string("-1");
    }
};
